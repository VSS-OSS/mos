
namespace MOS.Filter
{
    public class HisTreatmentXmlFilter : FilterBase
    {
        public short? XML_TYPE { get; set; }
        public bool? HAS_XML_URL { get; set; }
        public long? TREATMENT_ID { get; set; }
        public bool? HAS_XML_RESULT { get; set; }
        public bool? HAS_IS_EXPORTED_XML { get; set; }
        public HisTreatmentXmlFilter()
            : base()
        {
        }
    }
}
