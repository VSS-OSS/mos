
namespace MOS.Filter
{
    public class HisTransReqViewFilter : FilterBase
    {
        public string TDL_TREATMENT_CODE { get; set; }
        public long? TREATMENT_ID { get; set; }
        public long? TRANS_REQ_STT_ID { get; set; }
        public short? SETTLE_STT { get; set; }
        public HisTransReqViewFilter()
            : base()
        {
        }
    }
}
