
namespace MOS.Filter
{
    public class HisMimsPatientProfileFilter : FilterBase
    {
        /// <summary>
        /// Id benh nhan
        /// </summary>
        public long? PATIENT_ID { get; set; }
        /// <summary>
        /// Danh sach id benh nhan
        /// </summary>
        public System.Collections.Generic.List<long> PATIENT_IDs { get; set; }
        /// <summary>
        /// Id ho so dieu tri
        /// </summary>
        public long? TREATMENT_ID { get; set; }

        public HisMimsPatientProfileFilter()
            : base()
        {
        }
    }
}
