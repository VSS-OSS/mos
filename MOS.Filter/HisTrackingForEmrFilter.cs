using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.Filter
{
    public class HisTrackingForEmrFilter
    {
        public string TREATMENT_CODE__EXACT { get; set; }
        public long? TREATMENT_ID { get; set; }
        public long? TRACKING_TIME_FROM { get; set; }
        public long? TRACKING_TIME_TO { get; set; }
    }
}
