
using System.Collections.Generic;

namespace MOS.Filter
{
    /// <summary>
    /// Dieu kien loc ho so KSK (QD 831). Ho so duoc neo theo y lenh (SERVICE_REQ_ID/IDs)
    /// hoac ho so dieu tri (TREATMENT_ID/IDs) - KHONG neo thang theo benh nhan.
    /// PATIENT_ID / TDL_PATIENT_CODE chi giu lai de loc CRUD khi can (denormalized tren HIS_KSK_PROFILE).
    /// </summary>
    public class HisKskProfileFilter : FilterBase
    {
        public long? SERVICE_REQ_ID { get; set; }
        public List<long> SERVICE_REQ_IDs { get; set; }
        public long? TREATMENT_ID { get; set; }
        public List<long> TREATMENT_IDs { get; set; }

        public long? PATIENT_ID { get; set; }
        public string TDL_PATIENT_CODE__EXACT { get; set; }

        public HisKskProfileFilter()
            : base()
        {
        }
    }
}
