using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBranch;
using MOS.MANAGER.HisTransaction;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTransReq.CreateByService;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.License;
using MOS.SDO;
using MOS.TDO;
using MOS.UTILITY;
using SDA.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.QrPayment.Debt.MBB
{
    class HisTransactionProccesor : BusinessBase
    {
        private HIS_TRANSACTION recentHisTransaction;
        internal HisTransactionProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QrPaymentMBbankTDO tdo, HIS_TRANS_REQ hisTransReq, V_HIS_ROOM room, HIS_TREATMENT treatment, V_HIS_TREATMENT_FEE fee, List<HIS_SESE_TRANS_REQ> lstSereTransReq)
        {
            bool result = true;
            try
            {
                HIS_TRANSACTION transaction = this.MakeTransaction(tdo, hisTransReq, room, treatment, fee, lstSereTransReq);
                if (!DAOWorker.HisTransactionDAO.Create(transaction))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransaction_ThemMoiThatBai);
                    throw new Exception("Them moi thong tin HisTransaction that bai. Du lieu se bi rollback" + LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => transaction), transaction));
                }
                this.recentHisTransaction = transaction;
            }
            catch (Exception ex)
            {
                param.HasException = true;
                this.RollbackData();
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        private HIS_TRANSACTION MakeTransaction(QrPaymentMBbankTDO tdo, HIS_TRANS_REQ hisTransReq, V_HIS_ROOM room, HIS_TREATMENT treatment, V_HIS_TREATMENT_FEE fee, List<HIS_SESE_TRANS_REQ> lstSereTransReq)
        {
            HIS_TRANSACTION data = new HIS_TRANSACTION();
            MOS.MANAGER.Config.HisTransReqCFG.QrPayInfo payInfo = new HisTransReqCFG.QrPayInfo(); 
            if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION.HasValue && HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION.Value == HisTransReqCFG.QrCashierRoomOption.BY_CONFIG_KEY)
            {
                if (hisTransReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT)
                {
                    payInfo = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO;
                    data.CASHIER_ROOM_ID =payInfo.CashierRoom.ID;
                }
                else if (hisTransReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION)
                {
                    payInfo = HisTransReqCFG.QRPAYMENT_BILL_INFO;
                    data.CASHIER_ROOM_ID = payInfo.CashierRoom.ID;
                }
            }
            if (HisTransReqCFG.QRPAYMENT_STATUS_OPTION.HasValue && HisTransReqCFG.QRPAYMENT_STATUS_OPTION.Value == HisTransReqCFG.QrStatusOption.IS_ACTIVE_FALSE)
            {
                data.BEFORE_UL_CASHIER_ROOM_ID = payInfo.CashierRoom.ID;
                //data.BEFORE_UL_CASHIER_LOGINNAME = payInfo.CashierRoom;
                //data.BEFORE_UL_CASHIER_USERNAME = payInfo.Username;
            }
            if (hisTransReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || hisTransReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
            {
                payInfo = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO; 
                data.ACCOUNT_BOOK_ID = payInfo.AccountBook.ID;
                data.AMOUNT  = hisTransReq.AMOUNT;
                data.BILL_TYPE_ID  = payInfo.AccountBook.BILL_TYPE_ID;
                data.BUYER_ACCOUNT_NUMBER  = treatment.TDL_PATIENT_ACCOUNT_NUMBER ;
                data.BUYER_ADDRESS  = treatment.TDL_PATIENT_ADDRESS ;
                data.BUYER_NAME  = treatment.TDL_PATIENT_NAME ;
                data.BUYER_ORGANIZATION  = !String.IsNullOrWhiteSpace(treatment.TDL_PATIENT_WORK_PLACE) ? treatment.TDL_PATIENT_WORK_PLACE : treatment.TDL_PATIENT_WORK_PLACE_NAME;
                data.BUYER_TAX_CODE  = treatment.TDL_PATIENT_TAX_CODE ;
                data.BUYER_WORK_PLACE_ID  = treatment.TDL_PATIENT_WORK_PLACE_ID;
                data.CASHIER_LOGINNAME  = payInfo.Loginname;
                data.CASHIER_USERNAME  = payInfo.Username;
                data.CASHIER_ROOM_ID = payInfo.CashierRoom.ID;
                data.PAY_FORM_ID  = IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__QR;
                data.TRANS_REQ_ID  = hisTransReq.ID;
                data.TRANSACTION_TIME  = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now).Value;
                data.TRANSACTION_TYPE_ID  = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TU;
                data.TREATMENT_ID = treatment.ID;
                data.TDL_SERE_SERV_DEPOSIT_COUNT  = IsNotNullOrEmpty(lstSereTransReq) ? lstSereTransReq.Count : 0;
                //data.IS_ACTIVE = MOS.HIS_TRANSACTION.QR_STATUS_OPTION;
            }
            if (hisTransReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT) 
            {
                payInfo = HisTransReqCFG.QRPAYMENT_BILL_INFO;
                data.ACCOUNT_BOOK_ID = payInfo.AccountBook.ID;
                decimal KC_AMOUNT = 0;
                if (IsNotNull(fee))
                {
                    KC_AMOUNT = (fee.TOTAL_DEPOSIT_AMOUNT.HasValue ? fee.TOTAL_DEPOSIT_AMOUNT.Value : 0) -
                        (fee.TOTAL_REPAY_AMOUNT.HasValue ? fee.TOTAL_REPAY_AMOUNT.Value : 0) - 
                        (fee.TOTAL_BILL_TRANSFER_AMOUNT.HasValue ? fee.TOTAL_BILL_TRANSFER_AMOUNT.Value : 0);
                }
                data.AMOUNT = hisTransReq.AMOUNT + KC_AMOUNT;
                data.BILL_TYPE_ID = payInfo.AccountBook.BILL_TYPE_ID;
                data.BUYER_ACCOUNT_NUMBER = treatment.TDL_PATIENT_ACCOUNT_NUMBER;
                data.BUYER_ADDRESS = treatment.TDL_PATIENT_ADDRESS;
                data.BUYER_NAME = treatment.TDL_PATIENT_NAME;
                data.BUYER_ORGANIZATION = !String.IsNullOrWhiteSpace(treatment.TDL_PATIENT_WORK_PLACE) ? treatment.TDL_PATIENT_WORK_PLACE : treatment.TDL_PATIENT_WORK_PLACE_NAME;
                data.BUYER_TAX_CODE = treatment.TDL_PATIENT_TAX_CODE;
                data.BUYER_WORK_PLACE_ID = treatment.TDL_PATIENT_WORK_PLACE_ID;
                data.CASHIER_LOGINNAME = payInfo.Loginname;
                data.CASHIER_USERNAME = payInfo.Username;
                data.PAY_FORM_ID = IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__QR;
                data.TRANS_REQ_ID = hisTransReq.ID;
                data.TRANSACTION_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now).Value;
                data.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TU;
                data.TREATMENT_ID = treatment.ID;
                //data.SERE_SERV_AMOUNT = AMOUNT;
                //data.IS_ACTIVE = MOS.HIS_TRANSACTION.QR_STATUS_OPTION;
            }
            if (hisTransReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT)
            {
                payInfo = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO;
                data.ACCOUNT_BOOK_ID = payInfo.AccountBook.ID;
                data.AMOUNT = hisTransReq.AMOUNT;
                data.BILL_TYPE_ID = payInfo.AccountBook.BILL_TYPE_ID;
                data.BUYER_ACCOUNT_NUMBER = treatment.TDL_PATIENT_ACCOUNT_NUMBER;
                data.BUYER_ADDRESS = treatment.TDL_PATIENT_ADDRESS;
                data.BUYER_NAME = treatment.TDL_PATIENT_NAME;
                data.BUYER_ORGANIZATION = !String.IsNullOrWhiteSpace(treatment.TDL_PATIENT_WORK_PLACE) ? treatment.TDL_PATIENT_WORK_PLACE : treatment.TDL_PATIENT_WORK_PLACE_NAME;
                data.BUYER_TAX_CODE = treatment.TDL_PATIENT_TAX_CODE;
                data.BUYER_WORK_PLACE_ID = treatment.TDL_PATIENT_WORK_PLACE_ID;
                data.CASHIER_LOGINNAME = payInfo.Loginname;
                data.CASHIER_USERNAME = payInfo.Username;
                data.PAY_FORM_ID = IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__QR;
                data.TRANS_REQ_ID = hisTransReq.ID;
                data.TRANSACTION_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now).Value;
                data.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TU;
                data.TREATMENT_ID = treatment.ID;
                //data.SERE_SERV_AMOUNT = AMOUNT;
                //data.IS_ACTIVE = ;
            }
            HisTransactionUtil.SetTdl(data, treatment);
            data.BANK_TRANSACTION_CODE = tdo.pg_transaction_number;
            DateTime paytime = DateTime.Parse(tdo.pg_paytime);
            data.BANK_TRANSACTION_TIME = IsNotNull(paytime) ? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(paytime) : Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
            return data;
        }

        /// <summary>
        /// Rollback du lieu
        /// </summary>
        /// <returns></returns>
        internal bool RollbackData()
        {
            bool result = true;
            if (this.recentHisTransaction != null)
            {
                if (!DAOWorker.HisTransactionDAO.Truncate(this.recentHisTransaction))
                {
                    LogSystem.Warn("Rollback thong tin recentHisTransactionDTO that bai. Can kiem tra lai log.");
                    result = false;
                }
                this.recentHisTransaction = null;
            }
            return result;
        }
    }
}
