namespace MOS.Filter
{
    public class HisMachineInspectionFilter : FilterBase
    {
        public long? MACHINE_ID { get; set; }
        public string MACHINE_CODE { get; set; }
        public HisMachineInspectionFilter()
            : base()
        {
        }
    }
}
