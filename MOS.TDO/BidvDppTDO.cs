using System.Collections.Generic;

namespace MOS.TDO
{
    /// <summary>
    /// BIDV Thu ho dinh danh (Outbound) - 2.1 API van tin: bidv/dpp/get-payment
    /// </summary>
    public class BidvDppGetPaymentTDO
    {
        /// <summary>Ma thanh toan (HIS: TRANS_REQ_CODE)</summary>
        public string paymentCode { get; set; }
    }

    /// <summary>
    /// BIDV Thu ho dinh danh (Outbound) - 2.2 API bao co: bidv/dpp/notify-payment
    /// </summary>
    public class BidvDppNotifyPaymentTDO
    {
        public string paymentCode { get; set; }
        public string amount { get; set; }
        /// <summary>So hach toan core BIDV</summary>
        public string coreRefNo { get; set; }
        /// <summary>Id khoan thanh toan HIS da tra ve o API van tin (TRANS_REQ_CODE)</summary>
        public string paymentIdentifier { get; set; }
        public string remark { get; set; }
        public string creditAccount { get; set; }
        public string creditAccountName { get; set; }
        public string debitAccount { get; set; }
        public string debitName { get; set; }
        public string debitBank { get; set; }
        /// <summary>HmacSHA256(amount|coreRefNo|paymentIdentifier) theo secret-key</summary>
        public string checksum { get; set; }
    }

    public class BidvDppResultTDO
    {
        public string statusCode { get; set; }
        /// <summary>Ten truong theo bang dac ta (viet sai chinh ta "desciption")</summary>
        public string desciption { get; set; }
        /// <summary>Ten truong theo mau response 2.1 cua dac ta, tra ca hai de BIDV doc truong nao cung duoc</summary>
        public string description { get; set; }
        public BidvDppPayloadTDO payload { get; set; }
    }

    public class BidvDppPayloadTDO
    {
        public string payerName { get; set; }
        public string payerAddress { get; set; }
        public string terminalCode { get; set; }
        public List<BidvDppPaymentTDO> payments { get; set; }
    }

    public class BidvDppPaymentTDO
    {
        public string paymentIdentifier { get; set; }
        public string paymentPeriod { get; set; }
        public string amount { get; set; }
        public string paymentDescription { get; set; }
        public int? matchAmount { get; set; }
        public string minAmount { get; set; }
        public string maxAmount { get; set; }
        public string extraInfo { get; set; }
        /// <summary>yyyy-MM-dd'T'HH:mm:ss</summary>
        public string expiredAt { get; set; }
    }
}
