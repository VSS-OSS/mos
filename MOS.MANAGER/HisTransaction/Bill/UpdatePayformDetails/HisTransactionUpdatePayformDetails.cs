using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisTransactionPayform;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransaction.Bill.UpdatePayformDetails
{
    class HisTransactionUpdatePayformDetails : BusinessBase
    {
        private HisTransactionPayformCreate hisTransactionPayformCreate;

        internal HisTransactionUpdatePayformDetails(CommonParam param)
            : base(param)
        {
            this.hisTransactionPayformCreate = new HisTransactionPayformCreate(param);
        }

        internal bool Run(HisTransactionUpdatePayformDetailsSDO data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                WorkPlaceSDO workPlace = null;
                HIS_TRANSACTION hisTransaction = null;
                HisTransactionUpdatePayformDetailsCheck checker = new HisTransactionUpdatePayformDetailsCheck(param);

                valid = valid && IsNotNull(data);
                valid = valid && checker.IsValidData(data);
                valid = valid && this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace);
                valid = valid && checker.VerifyTransaction(data, ref hisTransaction);
                valid = valid && checker.VerifyTotalAmount(data, hisTransaction);
                if (valid)
                {
                    this.ProcessUpdate(data);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                result = false;
            }
            return result;
        }

        private void ProcessUpdate(HisTransactionUpdatePayformDetailsSDO data)
        {
            // Lay danh sach hinh thuc thanh toan cu (chua bi xoa mem) cua giao dich
            HisTransactionPayformFilterQuery filter = new HisTransactionPayformFilterQuery();
            filter.TRANSACTION_ID = data.TransactionId;
            List<HIS_TRANSACTION_PAYFORM> oldPayforms = new HisTransactionPayformGet(param).Get(filter);

            // Chen cac hinh thuc thanh toan moi truoc (de co the rollback neu that bai)
            List<HIS_TRANSACTION_PAYFORM> newPayforms = this.BuildNewPayforms(data);
            if (!this.hisTransactionPayformCreate.CreateList(newPayforms))
            {
                throw new Exception("Them moi danh sach HisTransactionPayform that bai." + LogUtil.TraceData("newPayforms", newPayforms));
            }

            // Xoa mem (IS_DELETE = 1) tat ca hinh thuc cu cua giao dich
            if (IsNotNullOrEmpty(oldPayforms))
            {
                if (!DAOWorker.HisTransactionPayformDAO.DeleteList(oldPayforms))
                {
                    throw new Exception("Xoa mem danh sach HisTransactionPayform cu that bai." + LogUtil.TraceData("oldPayforms", oldPayforms));
                }
            }
        }

        private List<HIS_TRANSACTION_PAYFORM> BuildNewPayforms(HisTransactionUpdatePayformDetailsSDO data)
        {
            List<HIS_TRANSACTION_PAYFORM> result = new List<HIS_TRANSACTION_PAYFORM>();
            foreach (var item in data.PayformDetails)
            {
                HIS_TRANSACTION_PAYFORM payform = new HIS_TRANSACTION_PAYFORM();
                payform.TRANSACTION_ID = data.TransactionId;
                payform.PAY_FORM_ID = item.PayFormId;
                payform.BANK_ID = item.BankId;
                payform.AMOUNT = item.Amount;
                payform.SURCHARGE_AMOUNT = item.SurchargeAmount;
                payform.TOTAL_AMOUNT = item.TotalAmount;
                payform.FOREIGN_AMOUNT = item.ForeignAmount;
                payform.EXCHANGE_RATE = item.ExchangeRate;
                payform.CURRENCY_ID = item.CurrencyId;
                payform.CURRENCY_CODE = item.CurrencyCode;
                payform.IS_REMAINDER = (item.IsRemainder.HasValue && item.IsRemainder.Value) ? (short)1 : (short)0;
                payform.SORT_ORDER = item.SortOrder;
                payform.SURCHARGE_NAME = item.SurchargeName;
                result.Add(payform);
            }
            return result;
        }

        private void Rollback()
        {
            try
            {
                if (this.hisTransactionPayformCreate != null)
                {
                    this.hisTransactionPayformCreate.RollbackData();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
