using MOS.EFMODEL.DataModels;

namespace MOS.SDO
{
    public class HisDebateUpdateWithTrackingSDO
    {
        public HIS_DEBATE HisDebate { get; set; }
        public short? IsAutoCreateTracking { get; set; }
        public string TrackingContent { get; set; }
    }
}
