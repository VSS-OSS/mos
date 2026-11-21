namespace MOS.SDO
{
    public class HisBedHeldSDO
    {
        public long BedId { get; set; }

        public long BedLogId { get; set; }

        public long TreatmentBedRoomId { get; set; }

        public long TreatmentId { get; set; }

        public string TreatmentCode { get; set; }

        public string PatientName { get; set; }

        public long StartTime { get; set; }

        public long? FinishTime { get; set; }
    }
}
