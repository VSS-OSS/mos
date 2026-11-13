using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisBillGoods;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisPatient.UpdateInfo;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransaction.Bill.Adjustment
{
    class HisTransactionAdjustmentBill : BusinessBase
    {
        private HisTransactionCreate hisTransactionCreate;
        private HisSereServBillCreate hisSereServBillCreate;


        private HIS_TRANSACTION recentTransaction;

        internal HisTransactionAdjustmentBill()
            : base()
        {
            this.Init();
        }

        internal HisTransactionAdjustmentBill(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisSereServBillCreate = new HisSereServBillCreate(param);
            this.hisTransactionCreate = new HisTransactionCreate(param);
        }

        internal bool Run(HisAdjustmentBillSDO data, ref HisAdjustmentBillResultSDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                WorkPlaceSDO workPlace = null;
                V_HIS_ACCOUNT_BOOK hisAccountBook = null;
                HIS_TREATMENT treatment = null;
                HIS_TRANSACTION originalTransaction = null;
                List<V_HIS_SERE_SERV_BILL_1> sereServBillOriginals = null;
                List<HIS_SERE_SERV> lstSereServ = null;
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);
                HisTransactionCheck commonChecker = new HisTransactionCheck(param);
                HisTransactionAdjustmentBillCheck adjustmentBillCheck = new HisTransactionAdjustmentBillCheck(param);
                valid = valid && adjustmentBillCheck.VerifyRequireField(data);
                valid = valid && this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace);
                valid = valid && data.TreatmentId.HasValue && treatmentChecker.VerifyId(data.TreatmentId.Value, ref treatment);
                valid = valid && commonChecker.HasOriginalTransaction(data.OriginalTransactionId, data.TreatmentId, ref originalTransaction);
                valid = valid && commonChecker.IsUnlockAccountBook(data.Transaction.ACCOUNT_BOOK_ID, ref hisAccountBook);
                valid = valid && commonChecker.IsValidNumOrder(data.Transaction, hisAccountBook, false);
                valid = valid && commonChecker.IsCashierRoom(workPlace);
                valid = valid && commonChecker.HasNotFinancePeriod(data.Transaction);
                valid = valid && adjustmentBillCheck.IsValidAmount(data, ref sereServBillOriginals, ref lstSereServ);
                valid = valid && adjustmentBillCheck.HasNoSeseBillRepay(data, lstSereServ);

                if (valid)
                {
                    data.Transaction.CASHIER_ROOM_ID = workPlace.CashierRoomId.Value;
                    this.ProcessTransactionBill(data, hisAccountBook, treatment, originalTransaction, lstSereServ);
                    this.ProcessSereServBill(data, lstSereServ);

                    this.PassResult(data, ref resultData);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                result = false;
            }
            return result;
        }


        private void ProcessTransactionBill(HisAdjustmentBillSDO data, V_HIS_ACCOUNT_BOOK hisAccountBook, HIS_TREATMENT treatment, HIS_TRANSACTION originalTransaction, List<HIS_SERE_SERV> sereServs)
        {
            data.Transaction.BILL_TYPE_ID = hisAccountBook.BILL_TYPE_ID;
            data.Transaction.SALE_TYPE_ID = null;
            data.Transaction.SERE_SERV_AMOUNT = data.Transaction.AMOUNT;

            List<HIS_TRANSACTION> previous = null;
            HisTransactionUtil.SetTreatmentFeeInfo(data.Transaction, ref previous);
            HisTransactionUtil.SetTransactionInfo(data.Transaction, treatment, previous, sereServs);

            data.Transaction.ORIGINAL_TRANSACTION_ID = data.OriginalTransactionId;
            data.Transaction.TDL_ORIGINAL_EI_NUM_ORDER = originalTransaction.EINVOICE_NUM_ORDER;
            data.Transaction.TDL_ORIGINAL_EI_TIME = originalTransaction.EINVOICE_TIME;
            data.Transaction.TDL_ORIGINAL_EI_CODE = originalTransaction.INVOICE_CODE;
            data.Transaction.TDL_ORIGINAL_TRAN_CODE = originalTransaction.TRANSACTION_CODE;

            HisTransactionUtil.SetTreatmentFeeInfo(data.Transaction);

            if (!this.hisTransactionCreate.Create(data.Transaction, treatment))
            {
                throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
            }
            this.recentTransaction = data.Transaction;
        }

        private void ProcessSereServBill(HisAdjustmentBillSDO data, List<HIS_SERE_SERV> lstSereServ)
        {
            if (IsNotNull(lstSereServ))
            {
                data.SereServBills.ForEach(o =>
                {
                    o.BILL_ID = data.Transaction.ID;
                    o.TDL_BILL_TYPE_ID = data.Transaction.BILL_TYPE_ID;
                    o.TDL_TREATMENT_ID = data.TreatmentId.Value;
                    o.TDL_ORIGINAL_BILL_ID = data.OriginalTransactionId;
                    o.TDL_IS_ADJUSTMENT = Constant.IS_TRUE;

                    HisSereServBillUtil.SetTdl(o, lstSereServ.FirstOrDefault(f => f.ID == o.SERE_SERV_ID));
                });

                if (IsNotNullOrEmpty(lstSereServ) && !this.hisSereServBillCreate.CreateList(data.SereServBills))
                {
                    throw new Exception("Cap nhat thong tin BILL_ID cho yeu cau dich vu (His_Sere_Serv) that bai. Du lieu se bi rollback");
                }
            }
        }


        private void PassResult(HisAdjustmentBillSDO data, ref HisAdjustmentBillResultSDO resultData)
        {
            resultData = new HisAdjustmentBillResultSDO();
            resultData.TransactionBill = data.Transaction;
            resultData.SereServBills = data.SereServBills;
        }

        /// <summary>
        /// Xu ly de gan cac thong tin thoi gian theo gio server
        /// </summary>
        /// <param name="data"></param>
        private void SetServerTime(HisTransactionOtherBillSDO data)
        {
            //Neu cau hinh su dung gio server thi gan lai theo gio server cac du lieu thoi gian truyen len
            if (SystemCFG.IS_USING_SERVER_TIME && data != null)
            {
                long now = Inventec.Common.DateTime.Get.Now().Value;
                if (data.HisTransaction != null)
                {
                    data.HisTransaction.TRANSACTION_TIME = now;
                }
            }
        }

        private void Rollback()
        {
            try
            {
                this.hisTransactionCreate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
