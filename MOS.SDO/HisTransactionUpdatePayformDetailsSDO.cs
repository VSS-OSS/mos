using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisTransactionUpdatePayformDetailsSDO
    {
        public long TransactionId { get; set; }
        public long RequestRoomId { get; set; }
        public List<PayformDetailSDO> PayformDetails { get; set; }
    }

    public class PayformDetailSDO
    {
        public long PayFormId { get; set; }
        public long? BankId { get; set; }
        public decimal Amount { get; set; }
        public decimal? SurchargeAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal? ForeignAmount { get; set; }
        public decimal? ExchangeRate { get; set; }
        public long? CurrencyId { get; set; }
        public string CurrencyCode { get; set; }
        public bool? IsRemainder { get; set; }
        public short? SortOrder { get; set; }
        public string SurchargeName { get; set; }
    }
}
