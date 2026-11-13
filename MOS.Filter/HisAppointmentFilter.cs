
namespace MOS.Filter
{
    public class HisAppointmentFilter : FilterBase
    {
        public long? APPOINTMENT_DATE__FROM { get; set; }
        public long? APPOINTMENT_DATE__TO { get; set; }
        public string APPOINTMENT_CODE { get; set; }
        public string PHONE___EXACT { get; set; }
        public short? STATUS { get; set; }
        public short? REGISTER_SOURCE { get; set; }
        public string CCCD_NUMBER__EXACT { get; set; }
        public long? EXAM_ROOM_ID { get; set; }


        public HisAppointmentFilter()
            : base()
        {
        }
    }
}
