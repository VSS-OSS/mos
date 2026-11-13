using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisKskGeneralFilter : FilterBase
    {
        public long? SERVICE_REQ_ID { get; set; }

        public List<long> SERVICE_REQ_IDs { get; set; }

        // Loc theo benh nhan (person-keyed). HIS_KSK_GENERAL khong co cot benh nhan nen
        // duoc quy doi qua HIS_SERVICE_REQ o tang MANAGER (khong dua vao SO/Query).
        public long? TDL_PATIENT_ID { get; set; }
        public string TDL_PATIENT_CODE__EXACT { get; set; }

        public HisKskGeneralFilter()
            : base()
        {
        }
    }
}
