
namespace MOS.TDO
{
    public class HisTestServiceTypeTDO
    {
        public string TestServiceTypeCode { get; set; }
        public string TestServiceTypeName { get; set; }
        public bool IsSpecimen { get; set; }
        public bool ConfirmNoExcute { get; set; }
        public string SearchCode { get; set; }
        public string ConfirmNoExcuteReason { get; set; }
        public decimal? Amount { get; set; }
        public string Note { get; set; }
    }
}
