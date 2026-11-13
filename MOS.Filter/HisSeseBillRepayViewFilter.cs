
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisSeseBillRepayViewFilter : FilterBase
    {

        public long? REPAY_ID { get; set; }
        public long? SERE_SERV_BILL_ID { get; set; }

        public List<long> REPAY_IDs { get; set; }
        public List<long> SERE_SERV_BILL_IDs { get; set; }

        public long? TDL_BILL_ID { get; set; }
        public long? TDL_SERE_SERV_ID { get; set; }
        public long? TDL_TREATMENT_ID { get; set; }
        public List<long> TDL_BILL_IDs { get; set; }
        public List<long> TDL_SERE_SERV_IDs { get; set; }
        public List<long> TDL_TREATMENT_IDs { get; set; }

        public bool? IS_CANCEL { get; set; }


        public HisSeseBillRepayViewFilter()
            : base()
        {
        }
    }
}
