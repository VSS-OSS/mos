
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisPermissionFilter : FilterBase
    {
        public long? PERMISSION_TYPE_ID { get; set; }
        public List<long> PERMISSION_TYPE_IDs { get; set; }
        public string LOGINNAME { get; set; }
        public long? EFFECTIVE_DATE_FROM { get; set; }
        public long? EFFECTIVE_DATE_TO { get; set; }
        public long? EFFECTIVE_DATE__EXACT { get; set; }

        public HisPermissionFilter()
            : base()
        {
        }
    }
}
