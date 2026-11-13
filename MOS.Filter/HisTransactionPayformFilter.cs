
namespace MOS.Filter
{
    public class HisTransactionPayformFilter : FilterBase
    {
        public HisTransactionPayformFilter()
            : base()
        {
        }

        /// <summary>
        /// Ma giao dich (TRANSACTION_ID)
        /// </summary>
        public long? TRANSACTION_ID { get; set; }
    }
}
