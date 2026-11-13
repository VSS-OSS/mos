
using System.Collections.Generic;

namespace MOS.Filter
{
    /// <summary>
    /// Dieu kien loc cho API lay du lieu tong hop KSK (HisKskSync/GetKskData).
    /// Loc theo y lenh (SERVICE_REQ_ID/IDs) hoac ho so dieu tri (TREATMENT_ID/IDs).
    /// </summary>
    public class HisKskDataFilter : FilterBase
    {
        public long? SERVICE_REQ_ID { get; set; }
        public List<long> SERVICE_REQ_IDs { get; set; }
        public long? TREATMENT_ID { get; set; }
        public List<long> TREATMENT_IDs { get; set; }

        public HisKskDataFilter()
            : base()
        {
        }
    }
}
