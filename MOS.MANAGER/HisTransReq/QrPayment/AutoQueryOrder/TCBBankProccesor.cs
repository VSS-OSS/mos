using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.HisTransReq.TCB;
using MOS.TDO;
using Newtonsoft.Json;
using System;

namespace MOS.MANAGER.HisTransReq.QrPayment.AutoQueryOrder
{
    /// <summary>
    /// Job nen doi soat lai cac giao dich Techcombank da ghi nhan (API 4.5 Inquiry transaction).
    ///
    /// Khac voi CheckQrStatus\TCBBankProccesor: lop nay KHONG tao phieu thu, chi ghi ket qua doi soat
    /// vao nhom cot BANK_QUERY_*. Tra ve cau SQL UPDATE de job thuc thi hang loat.
    /// </summary>
    class TCBBankProccesor : BusinessBase
    {
        private const string UPDATE_SQL =
            "UPDATE HIS_TRANS_REQ SET BANK_QUERY_STATUS = '{0}',{1}BANK_QUERY_TIME = {2}, BANK_QUERY_RESPONSE = '{3}' WHERE ID = {4}";

        /// <summary>Gioi han do dai JSON ghi vao BANK_QUERY_RESPONSE de tranh vuot kich thuoc cot.</summary>
        private const int MAX_RESPONSE_LENGTH = 3900;

        internal TCBBankProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QueryOrderModel order, ref string updateTransReq)
        {
            bool result = false;
            try
            {
                if (!IsNotNull(order) || string.IsNullOrWhiteSpace(order.REQUEST_ID))
                {
                    LogSystem.Error("TCB doi soat: thieu REQUEST_ID (transaction_log_id). HIS_TRANS_REQ.ID="
                        + (IsNotNull(order) ? order.ID.ToString() : "null"));
                    return false;
                }

                if (!TCBUtil.IsConnectionConfigured())
                {
                    //vCong 62522: job nen, khong co nguoi xem param -> log da phan loai nguon loi
                    LogSystem.Error(IntegrationErrorMessage.TagText(ErrorSource.Config, TCBApiClient.PARTNER,
                        "TCB doi soat: thieu cau hinh ket noi (MOS.MANAGER.TCB.BaseURI/ClientId/ClientSecret/PrivateKeyPath/PublicKeyPath), bo qua"));
                    return false;
                }

                TCBInquiryResultTDO queryResult = null;
                TCBApiClient client = new TCBApiClient(param);
                TCBInquiryRequestTDO request = new TCBInquiryRequestTDO { transaction_log_id = order.REQUEST_ID };

                if (!client.Inquiry(request, ref queryResult) || !IsNotNull(queryResult))
                {
                    LogSystem.Error(string.Format(
                        "TCB doi soat: goi API Inquiry that bai. code={0} message={1} HIS_TRANS_REQ.ID={2}",
                        client.LastMetaCode, client.LastMetaMessage, order.ID));
                    if (client.LastError != null)
                    {
                        LogSystem.Error(IntegrationErrorMessage.TagException(client.LastError, TCBApiClient.PARTNER) + " HIS_TRANS_REQ.ID=" + order.ID);
                    }
                    return false;
                }

                bool matched = queryResult.transaction_status == BankUtil.TCB_STATUS_SUCCESS;

                string responseJson = TCBUtil.EscapeSql(
                    TCBUtil.Truncate(JsonConvert.SerializeObject(queryResult), MAX_RESPONSE_LENGTH));

                string amountClause = queryResult.accounted_amount > 0
                    ? "BANK_QUERY_AMOUNT = " + queryResult.accounted_amount.ToString(System.Globalization.CultureInfo.InvariantCulture) + ","
                    : "";

                updateTransReq = string.Format(UPDATE_SQL,
                    matched ? BankUtil.Success : BankUtil.Fail,
                    amountClause,
                    Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now),
                    responseJson,
                    order.ID);

                if (!matched)
                {
                    LogSystem.Warn(string.Format(
                        "TCB doi soat: trang thai ngan hang khong phai SUCCESS. HIS_TRANS_REQ.ID={0} status={1}",
                        order.ID, queryResult.transaction_status));
                }

                result = true;
            }
            catch (Exception ex)
            {
                param.HasException = true;
                LogSystem.Error(ex);
                LogSystem.Error(IntegrationErrorMessage.TagException(ex, TCBApiClient.PARTNER) + " HIS_TRANS_REQ.ID=" + (IsNotNull(order) ? order.ID.ToString() : "null"));
                result = false;
            }
            return result;
        }
    }
}
