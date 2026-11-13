
namespace MOS.Filter
{
    //vCong60263: Dieu kien tra cuu Nhat ky gui XML (HIS_TREATMENT_XML_LOG)
    public class HisTreatmentXmlLogFilter : FilterBase
    {
        //Loai du lieu gui: 1 = XML 130 len Cong giam dinh BHYT
        public short? XML_TYPE { get; set; }
        public long? TREATMENT_ID { get; set; }
        public string TREATMENT_CODE { get; set; }
        public long? SEND_TIME_FROM { get; set; }
        public long? SEND_TIME_TO { get; set; }
        //1 = tu dong theo lich, 2 = can bo gui tay
        public short? SEND_MODE { get; set; }
        //1 = thanh cong, 0 = that bai
        public short? SEND_RESULT { get; set; }
        public string SEND_ROUND_CODE { get; set; }

        public HisTreatmentXmlLogFilter()
            : base()
        {
        }
    }
}
