using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq.VCB;
using MOS.TDO;
using Newtonsoft.Json;
using System;

namespace MOS.MANAGER.HisTransReq.QrPayment.AutoQueryOrder
{
    /// <summary>
    /// Job nen doi soat lai cac giao dich Vietcombank ACQHUB da ghi nhan (muc 3.8 /inquiry).
    ///
    /// Lop nay KHONG tao phieu thu, chi ghi ket qua doi soat vao nhom cot BANK_QUERY_*.
    /// Tra ve cau SQL UPDATE de job thuc thi hang loat.
    /// </summary>
    class VCBankProccesor : BusinessBase
    {
        private const string UPDATE_SQL =
            "UPDATE HIS_TRANS_REQ SET BANK_QUERY_STATUS = '{0}',{1}BANK_QUERY_TIME = {2}, BANK_QUERY_RESPONSE = '{3}' WHERE ID = {4}";

        /// <summary>Gioi han do dai JSON ghi vao BANK_QUERY_RESPONSE de tranh vuot kich thuoc cot.</summary>
        private const int MAX_RESPONSE_LENGTH = 3900;

        internal VCBankProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QueryOrderModel order, ref string updateTransReq)
        {
            bool result = false;
            try
            {
                if (!IsNotNull(order) || string.IsNullOrWhiteSpace(order.BANK_TRANSACTION_CODE) || !order.AMOUNT.HasValue)
                {
                    LogSystem.Error("VCB doi soat: thieu paymentRef/so tien. HIS_TRANS_REQ.ID=" + (IsNotNull(order) ? order.ID.ToString() : "null"));
                    return false;
                }

                HisTransReqCFG.VCBConfigInfo cfg = HisTransReqCFG.CONFIG_VCB_INFO;
                if (!VCBUtil.IsAcqHub(cfg) || !VCBUtil.IsConnectionConfigured() || string.IsNullOrWhiteSpace(BankUtil.VCBAcqUrlInquiry))
                {
                    //vCong 62522: job nen, khong co nguoi xem param -> log da phan loai nguon loi
                    LogSystem.Error(IntegrationErrorMessage.TagText(ErrorSource.Config, VCBApiClient.PARTNER,
                        "VCB doi soat: thieu cau hinh ket noi ACQHUB (PartnerCode trong VCBInfo, MOS.MANAGER.Vietcombank.* trong Web.config), bo qua"));
                    return false;
                }

                string billNumber = !string.IsNullOrWhiteSpace(order.TRANS_REQ_CODE) ? order.TRANS_REQ_CODE : order.ORDER_CODE;
                VCBAcqInquiryTDO request = MOS.MANAGER.HisTransReq.CheckQrStatus.VCBankProccesor.MakeInquiryData(
                    billNumber, order.BANK_TRANSACTION_CODE, order.AMOUNT.Value, order.MERCHANT_CODE, order.TERMINAL_ID, cfg);

                VCBAcqInquiryResultTDO queryResult = null;
                VCBApiClient client = new VCBApiClient(param);
                if (!client.Inquiry(request, ref queryResult) || !IsNotNull(queryResult))
                {
                    LogSystem.Error(string.Format("VCB doi soat: goi API inquiry that bai. http={0} HIS_TRANS_REQ.ID={1}", client.LastHttpCode, order.ID));
                    if (client.LastError != null)
                    {
                        LogSystem.Error(IntegrationErrorMessage.TagException(client.LastError, VCBApiClient.PARTNER) + " HIS_TRANS_REQ.ID=" + order.ID);
                    }
                    return false;
                }

                if (queryResult.code != BankUtil.VCB_ACQ_CODE_SUCCESS)
                {
                    LogSystem.Error(IntegrationErrorMessage.TagText(ErrorSource.Partner, VCBApiClient.PARTNER,
                        string.Format("VCB doi soat: VCB tra loi code={0} message={1}. HIS_TRANS_REQ.ID={2}", queryResult.code, queryResult.message, order.ID)));
                    return false;
                }

                string verifyError = null;
                bool checksumError = false;
                if (!MOS.MANAGER.HisTransReq.CheckQrStatus.VCBankProccesor.VerifyResponse(request, queryResult, ref verifyError, ref checksumError))
                {
                    LogSystem.Error(IntegrationErrorMessage.TagText(checksumError ? ErrorSource.Config : ErrorSource.Partner, VCBApiClient.PARTNER,
                        "VCB doi soat: phan hoi khong khop (" + verifyError + "). HIS_TRANS_REQ.ID=" + order.ID));
                    return false;
                }

                bool matched = VCBUtil.IsPayStatusSuccess(queryResult.payStatus);
                string responseJson = VCBUtil.EscapeSql(VCBUtil.Truncate(JsonConvert.SerializeObject(queryResult), MAX_RESPONSE_LENGTH));
                string amountClause = queryResult.amount.HasValue && queryResult.amount.Value > 0
                    ? "BANK_QUERY_AMOUNT = " + queryResult.amount.Value.ToString(System.Globalization.CultureInfo.InvariantCulture) + ","
                    : "";

                updateTransReq = string.Format(UPDATE_SQL,
                    matched ? BankUtil.Success : BankUtil.Fail,
                    amountClause,
                    Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now),
                    responseJson,
                    order.ID);

                if (!matched)
                {
                    LogSystem.Warn(string.Format("VCB doi soat: trang thai ngan hang khong phai thanh cong. HIS_TRANS_REQ.ID={0} payStatus={1} payDesc={2}",
                        order.ID, queryResult.payStatus, queryResult.payDesc));
                }

                result = true;
            }
            catch (Exception ex)
            {
                param.HasException = true;
                LogSystem.Error(ex);
                LogSystem.Error(IntegrationErrorMessage.TagException(ex, VCBApiClient.PARTNER) + " HIS_TRANS_REQ.ID=" + (IsNotNull(order) ? order.ID.ToString() : "null"));
                result = false;
            }
            return result;
        }
    }
}
