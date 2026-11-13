using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class VCBTokenRequestTDO
    {
        public string gran_type { get; set; }
        public string client_id { get; set; }
        public string client_secret { get; set; }
    }

    public class VCBTokenTDO
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public string expires_in { get; set; }
        public string scope { get; set; }
        public DateTime? expires_at { get; set; }  // mình tự tính thêm
    }

    public class VCBCreateOrderTDO
    {
        public ContextTDO context { get; set; }
        public PayloadTDO payload { get; set; }
        public string signature { get; set; }
    }

    public class ContextTDO
    {
        public string appId { get; set; }
        public string messageId { get; set; }
        public string messageTime { get; set; }
        public RoutingTDO routing { get; set; }
        public ContextTDO() { }
        public ContextTDO(string appId, string messageId, string messageTime, RoutingTDO routing)
        {
            this.appId = appId;
            this.messageId = messageId;
            this.messageTime = messageTime;
            this.routing = routing;
        }
    }

    public class RoutingTDO
    {
        public string serviceCode { get; set; }
        public RoutingTDO() { }
        public RoutingTDO (string serviceCode){
            this.serviceCode = serviceCode;
        }
    }

    public class PayloadTDO
    {
        public string merchName { get; set; }
        public string merchType { get; set; }
        public string MID { get; set; }
        public string TID { get; set; }
        public string qrType { get; set; }
        public string country { get; set; }
        public string productId { get; set; }
        public string transId { get; set; }
        public string billNumber { get; set; }
        public AmountTDO amount { get; set; }
        public string expiryTime { get; set; }
        public string remark { get; set; }
        public string masterCode { get; set; }
        public string tipAndFee { get; set; }
        public string consumerId { get; set; }
        public string purpose { get; set; }
        public PayloadTDO() {
            merchName = "";
            merchType = "";
            TID = "";
            productId = "";
            transId = "";
            billNumber = "";
            expiryTime = "";
            remark = "";
            tipAndFee = "";
            consumerId = "";
        }
    }

    public class AmountTDO
    {
        public decimal amount { get; set; }
        public string currency { get; set; }
        public AmountTDO() { }
        public AmountTDO(decimal amount, string currency)
        {
            this.amount = amount;
            this.currency = currency;
        }
    }

    public class VCBCreateOrderResultTDO
    {
        public ContextResult context { get; set; }
        public PayloadResult payload { get; set; }
        public string signature { get; set; }
    }

    public class ContextResult
    {
        public string appId { get; set; }
        public string messageId { get; set; }
        public string refMessageId { get; set; }
        public string messageTime { get; set; }
        public ResponseStatus responseStatus { get; set; }
    }

    public class ResponseStatus
    {
        public string status { get; set; }
        public string errorCode { get; set; }
        public string errorMessage { get; set; }
    }

    public class PayloadResult
    {
        public string data { get; set; }
    }

    //public class VCBCreateOrderResultTDO
    //{
    //    public string code { get; set; }
    //    public string message { get; set; }
    //    public string subCode { get; set; }
    //    public string subMessage { get; set; }
    //    public string requestId { get; set; }
    //    public string serverTime { get; set; }
    //    public string operation { get; set; }
    //    public string nodeIn { get; set; }
    //    public string noteOut { get; set; }
    //    public string qrPayload { get; set; }
    //    public string paymentRef { get; set; }
    //    public string paymentName { get; set; }
    //    public string paymentUrl { get; set; }
    //    public string checkSum { get; set; }
    //}

    public class VCBCancelOrderTDO
    {
        public string mid { get; set; }
        public string tid { get; set; }
        public string partnerCode { get; set; }
        public string billNumber { get; set; }
        public string amount { get; set; }
        public string paymentRef { get; set; }
        public string requestId { get; set; }
        public string redirect { get; set; }
        public string ipn { get; set; }

        //public AuditData auditData { get; set; }
        public string checkSum { get; set; }
    }

    public class VCBCancelOrderResultTDO
    {
        public string code { get; set; }
        public string message { get; set; }
        public string subCode { get; set; }
        public string subMessage { get; set; }
        public string requestId { get; set; }
        public string serverTime { get; set; }
        public string operation { get; set; }
        public string nodeIn { get; set; }
        public string noteOut { get; set; }
        public string success { get; set; }
        public string idQrCode { get; set; }
        public string checkSum { get; set; }
    }

    #region VCB Acquirer Hub (ACQHUB) - tai lieu VCBPARTNER v1.1.0

    /// <summary>Muc 2.3.1 Audit Data</summary>
    public class VCBAcqAuditDataTDO
    {
        public string channel { get; set; }
        public string channelIp { get; set; }
        public string channelUser { get; set; }
        public string channelUserBranch { get; set; }
        public string channelTime { get; set; }
    }

    /// <summary>Muc 2.3.2 Url callback</summary>
    public class VCBAcqUrlCallbackTDO
    {
        public string success { get; set; }
        public string failure { get; set; }
    }

    /// <summary>Cac truong chung cua response chieu HIS -> VCB (muc 2.2)</summary>
    public class VCBAcqBaseResultTDO
    {
        public string code { get; set; }
        public string message { get; set; }
        public string subCode { get; set; }
        public string subMessage { get; set; }
        public string requestId { get; set; }
        public string serverTime { get; set; }
        public string operation { get; set; }
        public string nodeIn { get; set; }
        public string nodeOut { get; set; }
        public string checksum { get; set; }
    }

    /// <summary>Muc 3.3 Khoi tao thanh toan - request</summary>
    public class VCBAcqInitializeTDO
    {
        public string mid { get; set; }
        public string tid { get; set; }
        public string partnerCode { get; set; }
        public string billNumber { get; set; }
        public decimal amount { get; set; }
        public string billInfo { get; set; }
        public string payType { get; set; }
        public string expDate { get; set; }
        public string requestId { get; set; }
        public VCBAcqUrlCallbackTDO redirect { get; set; }
        public VCBAcqUrlCallbackTDO ipn { get; set; }
        public VCBAcqAuditDataTDO auditData { get; set; }
        public string checksum { get; set; }
    }

    /// <summary>Muc 3.3 Khoi tao thanh toan - response</summary>
    public class VCBAcqInitializeResultTDO : VCBAcqBaseResultTDO
    {
        public string qrPayload { get; set; }
        public string paymentRef { get; set; }
        public string paymentName { get; set; }
        public string paymentUrl { get; set; }
    }

    /// <summary>Muc 3.5 Huy hoa don thanh toan - request</summary>
    public class VCBAcqCancelInvoiceTDO
    {
        public string mid { get; set; }
        public string tid { get; set; }
        public string partnerCode { get; set; }
        public string billNumber { get; set; }
        public decimal amount { get; set; }
        public string paymentRef { get; set; }
        public string requestId { get; set; }
        public VCBAcqAuditDataTDO auditData { get; set; }
        public string checksum { get; set; }
    }

    /// <summary>Muc 3.5 Huy hoa don thanh toan - response</summary>
    public class VCBAcqCancelInvoiceResultTDO : VCBAcqBaseResultTDO
    {
        public bool? success { get; set; }
        public string idQrCode { get; set; }
    }

    /// <summary>Muc 3.8 Truy van thong tin tinh trang hoa don - request</summary>
    public class VCBAcqInquiryTDO
    {
        public string mid { get; set; }
        public string tid { get; set; }
        public string partnerCode { get; set; }
        public string billNumber { get; set; }
        public string paymentRef { get; set; }
        public decimal amount { get; set; }
        public string payType { get; set; }
        public string requestId { get; set; }
        public VCBAcqAuditDataTDO auditData { get; set; }
        public string checksum { get; set; }
    }

    /// <summary>Muc 3.8 Truy van thong tin tinh trang hoa don - response</summary>
    public class VCBAcqInquiryResultTDO : VCBAcqBaseResultTDO
    {
        public string mobile { get; set; }
        public string debitBankCode { get; set; }
        public string creditBankCode { get; set; }
        public string debitAccountNo { get; set; }
        public string debitAccountCurrency { get; set; }
        public string debitAccountName { get; set; }
        public string creditAccountNo { get; set; }
        public string creditAccountCurrency { get; set; }
        public string creditAccountName { get; set; }
        public string payRef { get; set; }
        public string txnDate { get; set; }
        public string remark { get; set; }
        public decimal? amount { get; set; }
        public string tid { get; set; }
        public string billNumber { get; set; }
        public string mid { get; set; }
        public string partnerRefId { get; set; }
        public string teller { get; set; }
        public string sequence { get; set; }
        public string postingDate { get; set; }
        public string pcTime { get; set; }
        public string costCenter { get; set; }
        public object addData { get; set; }
        public string payStatus { get; set; }
        public string payDesc { get; set; }
        public string payType { get; set; }
        public string paymentSource { get; set; }
    }

    #endregion

}
