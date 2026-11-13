using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.HisTransaction.InvoiceZaloNotify;
using MOS.SDO;
using System;

namespace MOS.MANAGER.HisTransaction
{
    public partial class HisTransactionManager
    {
        /// <summary>
        /// Gửi Zalo ZNS thông báo hóa đơn điện tử cho bệnh nhân.
        /// </summary>
        public ApiResultObject<SendInvoiceZaloResultSDO> SendInvoiceZalo(SendInvoiceZaloSDO data)
        {
            ApiResultObject<SendInvoiceZaloResultSDO> result = new ApiResultObject<SendInvoiceZaloResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                if (valid && data.TreatmentId <= 0)
                {
                    param.HasException = true;
                    param.Messages.Add("Thiếu thông tin hồ sơ điều trị");
                    valid = false;
                }
                if (valid && string.IsNullOrWhiteSpace(data.TransactionCode))
                {
                    param.HasException = true;
                    param.Messages.Add("Thiếu mã tra cứu (mã giao dịch)");
                    valid = false;
                }

                SendInvoiceZaloResultSDO resultData = null;
                if (valid)
                {
                    resultData = new ZaloInvoiceNotifyService(param).Send(data);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }
    }
}
