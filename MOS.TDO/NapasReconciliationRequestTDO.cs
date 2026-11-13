using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class NapasReconciliationRequestTDO
    {
        public NapasHeaderTDO header { get; set; }
        public NapasReconciliationPayloadTDO payload { get; set; }
    }
    public class NapasReconciliationPayloadTDO
    {
        public string beginDate { get; set; }
        public string endDate { get; set; }
        public string receivingReport { get; set; }
        public string reportId { get; set; }
        public string creationDateTime { get; set; }
        public int pageNumber { get; set; }
        public int totalPage { get; set; }
        public List<NapasReconciliationTranxDetailTDO> tranxDetail { get; set; }
    }
    public class NapasReconciliationTranxDetailTDO
    {
        public string id { get; set; }
        public string transDateTime { get; set; }
        public string amount { get; set; }
        public string issueBank { get; set; }
        public string status { get; set; }
        public string beneficiaryBank { get; set; }
        public string realMerchantAccount { get; set; }
        public string mcc { get; set; }
        public string refId { get; set; }
        public string creditTrace { get; set; }
        public string creditReferenceNumber { get; set; }
        public string reserveInfo { get; set; }
    }
    public class NapasReconciliationResponseTDO
    {
        public string code { get; set; }
        public string message { get; set; }
        public NapasReconciliationResponseTDO() { }
        public NapasReconciliationResponseTDO(string code, string message)
        {
            this.code = code;
            this.message = message;
        }
    }
}
