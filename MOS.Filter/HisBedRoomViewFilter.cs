
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisBedRoomViewFilter : FilterBase
    {
        public long? DEPARTMENT_ID { get; set; }
        public List<long> DEPARTMENT_IDs { get; set; }
        public long? PAYER_BANK_ID { get; set; }
        public string PAYER_ACCOUNT { get; set; }
        public HisBedRoomViewFilter()
            : base()
        {
        }
    }
}
