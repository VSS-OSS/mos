
namespace MOS.Filter
{
    public class HisPayFormBankFeeFilter : FilterBase
    {
        public HisPayFormBankFeeFilter()
            : base()
        {
        }

        /// <summary>
        /// Loc theo hinh thuc thanh toan (PAY_FORM_ID)
        /// </summary>
        public long? PAY_FORM_ID { get; set; }
    }
}
