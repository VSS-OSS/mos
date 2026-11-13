using System.Collections.Generic;

namespace MOS.Filter
{
    public class HisRegisterReqFilter : FilterBase
    {
        public List<long> REGISTER_GATE_IDs { get; set; }
        public long? REGISTER_GATE_ID { get; set; }
        public long? REGISTER_TIME_FROM { get; set; }
        public long? REGISTER_TIME_TO { get; set; }
        public long? PATIENT_ID { get; set; }
        public string CARD_CODE__EXACT { get; set; }
        public string SERVICE_CODE__EXACT { get; set; }
        public long? CALL_DATE { get; set; }
        public long? REGISTER_DATE { get; set; }

        /// <summary>
        /// So dinh danh nguoi benh da dung khi lay so (CCCD/CMND hoac ma the BHYT).
        /// Hau to __EXACT la BAT BUOC de ExpressionPropertySuffixChecker khong chan query.
        /// </summary>
        public string IDENTITY_NUMBER__EXACT { get; set; }

        public HisRegisterReqFilter()
            : base()
        {
        }
    }
}
