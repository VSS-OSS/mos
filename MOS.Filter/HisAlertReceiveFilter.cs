
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisAlertReceiveFilter : FilterBase
    {
        public long? ALERT_ID { get; set; }
        public long? DEPARTMENT_ID { get; set; }

        public List<long> DEPARTMENT_IDs { get; set; }
        public List<long> ALERT_IDs { get; set; }
        public HisAlertReceiveFilter()
            : base()
        {
        }
    }
}
