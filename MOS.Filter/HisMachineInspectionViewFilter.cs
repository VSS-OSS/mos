namespace MOS.Filter
{
    public class HisMachineInspectionViewFilter : FilterBase
    {
        public long? MACHINE_ID { get; set; }
        public string MACHINE_CODE { get; set; }
        public HisMachineInspectionViewFilter()
            : base()
        {
        }
    }
}
