namespace MOS.MANAGER.HisBedLog.HeldBed
{
    internal class BedUsingRange
    {
        internal long BedId { get; set; }

        internal long StartTime { get; set; }

        internal long? FinishTime { get; set; }

        internal BedUsingRange(long bedId, long startTime, long? finishTime)
        {
            BedId = bedId;
            StartTime = startTime;
            FinishTime = finishTime;
        }
    }
}
