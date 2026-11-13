using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class TransReqCreateSDO
    {
        public long? TreatmentId { get; set; }
        public long TransReqType { get; set; }
        public List<long> SereServIds { get; set; }
        public decimal? Amount { get; set; }
        public long? RequestRoomId { get; set; }
        public long? DepositReqId { get; set; }
        public long? TransactionId { get; set; }
        public List<long> TransactionIds { get; set; }

        //hoàn tiền
        public string BankCode { get; set; }
        public string SourceAccount { get; set; }
        public string BenAccount { get; set; }
        public string BenAccountName { get; set; }
        public string BenBankCode { get; set; }
        public string BenDescription { get; set; }
    }
}
