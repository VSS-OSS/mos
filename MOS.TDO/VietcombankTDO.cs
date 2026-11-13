using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class VietcombankInquiryTDO
    {
        public VietcombankContextTDO context { get; set; }
        public VietcombankPayloadInquiryTDO payload { get; set; }
        public string signature { get; set; }
    }

    public class VietcombankContextTDO
    {
        public string channelId { get; set; }
        public string channelRefNumber { get; set; }
        public string requestDateTime { get; set; }
    }

    public class VietcombankPayloadInquiryTDO
    {
        public string customerCode { get; set; }
        public string providerId { get; set; }
        public string serviceId { get; set; }
    }

    public class VietcombankInquiryResultTDO
    {
        public VietcombankContextResultTDO context { get; set; }
        public VietcombankPayloadInquiryResultTDO payload { get; set; }
        public string signature { get; set; }
    }

    public class VietcombankContextResultTDO
    {
        public string channelId { get; set; }
        public string channelRefNumber { get; set; }
        public int errorCode { get; set; }
        public string errorMessage { get; set; }
        public string requestDateTime { get; set; }
        public string responseMsgId { get; set; }
        public string status { get; set; }
        public VietcombankContextResultTDO() { }
        public VietcombankContextResultTDO(string channelId, string channelRefNumber, int errorCode, string errorMessage, string requestDateTime, string status)
        {
            this.channelId = channelId;
            this.channelRefNumber = channelRefNumber;
            this.errorCode = errorCode;
            this.errorMessage = errorMessage;
            this.requestDateTime = requestDateTime;
            this.responseMsgId = Guid.NewGuid().ToString();
            this.status = status;
        }
        public VietcombankContextResultTDO(int errorCode, string errorMessage)
        {
            this.errorCode = errorCode;
            this.errorMessage = errorMessage;
        }

    }

    public class VietcombankPayloadInquiryResultTDO
    {
        public string customerCode { get; set; }
        public string paymentSequence { get; set; }
        public List<VietcombankPayloadBillResultTDO> bills { get; set; }
    }

    public class VietcombankPayloadBillResultTDO
    {
        public string amount { get; set; }
        public string billId { get; set; }
        public List<VietcombankPayloadBillFieldTDO> addnlFields { get; set; }
    }

    public class VietcombankPayloadBillFieldTDO
    {
        public string fieldId { get; set; }
        public string fieldValue { get; set; }
    }

    public class VietcombankPaymentTDO
    {
        public VietcombankContextTDO context { get; set; }
        public VietcombankPaymentPayloadTDO payload { get; set; }
        public string signature { get; set; }
    }

    public class VietcombankPaymentPayloadTDO
    {
        public string providerId { get; set; }
        public string serviceId { get; set; }
        public string billerDivisionKey { get; set; }
        public string customerCode { get; set; }
        public string totalPaymentAmount { get; set; }
        public string paymentMode { get; set; }
        public string internalTransactionRefNo { get; set; }
        public List<VietcombankPaymentPayloadBillTDO> bills { get; set; }
        public string signature { get; set; }
    }

    public class VietcombankPaymentPayloadBillTDO
    {
        public string amount { get; set; }
        public string billId { get; set; }
        public List<VietcombankPayloadBillFieldTDO> addnlFields { get; set; }
    }

    public class VietcombankPaymentResultTDO
    {
        public VietcombankContextResultTDO context { get; set; }
        public VietcombankPaymentPayloadResultTDO payload { get; set; }
        public string signature { get; set; }
    }

    public class VietcombankPaymentPayloadResultTDO
    {
        public string providerId { get; set; }
        public string serviceId { get; set; }
        public List<VietcombankPayloadPaymentBillResultTDO> bills { get; set; }
    }

    public class VietcombankPayloadPaymentBillResultTDO
    {
        public string amount { get; set; }
        public string billErrCode { get; set; }
        public string billErrDesc { get; set; }
        public string billId { get; set; }
    }
}
