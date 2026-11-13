
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisAlertDepartmentFilter : FilterBase
    {
        public long? DEPARTMENT_ID { get; set; }
        public long? RECEIVE_DEPARTMENT_ID { get; set; }

        public List<long> DEPARTMENT_IDs { get; set; }
        public List<long> RECEIVE_DEPARTMENT_IDs { get; set; }
        public HisAlertDepartmentFilter()
            : base()
        {
        }
    }
}
