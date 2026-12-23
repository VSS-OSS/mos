
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisTreatmentFeeViewFilter : FilterBase
    {
        public bool? IS_PAUSE { get; set; }

        /// <summary>
        /// Loc theo trang thai duyet du dieu kien ra vien.
        /// 1 = da duyet; 0 = chua duyet; khong gui = lay tat ca (giu nguyen hanh vi cu).
        /// </summary>
        public short? IS_APPROVE_FINISH { get; set; }

        public decimal? TOTAL_HEIN_PRICE__GREATER_THAN { get; set; }
        public long? PATIENT_ID { get; set; }
        public short? IS_LOCK_HEIN { get; set; }
        public string VIR_PATIENT_NAME { get; set; }
        public string PATIENT_CODE { get; set; }
        public string TREATMENT_CODE { get; set; }

        public long? TDL_TREATMENT_TYPE_ID { get; set; }
        public long? END_DEPARTMENT_ID { get; set; }
        public long? TDL_PATIENT_TYPE_ID { get; set; }

        public List<long> PATIENT_IDs { get; set; }
        public List<long> TDL_TREATMENT_TYPE_IDs { get; set; }
        public List<long> END_DEPARTMENT_IDs { get; set; }
        public List<long> BRANCH_IDs { get; set; }
        public List<long> TDL_PATIENT_TYPE_IDs { get; set; }

        public long? BRANCH_ID { get; set; }
        public long? IN_DATE_FROM { get; set; }
        public long? IN_DATE_TO { get; set; }
        public long? OUT_TIME_FROM { get; set; }
        public long? OUT_TIME_TO { get; set; }
        public long? OUT_DATE_FROM { get; set; }
        public long? OUT_DATE_TO { get; set; }

        public string TREATMENT_CODE__EXACT { get; set; }
        public string PATIENT_CODE__EXACT { get; set; }
        public string IN_CODE__EXACT { get; set; }
        public string TDL_HEIN_CARD_NUMBER__EXACT { get; set; }
        public string TDL_HEIN_CARD_NUMBER__END_WITH { get; set; }
        public string KEY_WORD__VIR_PATIENT_NAME__PATIENT_CODE__TREATMENT_CODE__GENDER_NAME { get; set; }

        public bool? HAS_LOCK_HEIN { get; set; }
        public bool? HAS_HEIN_APPROVAL { get; set; }
        public bool? HAS_PAY { get; set; }

        public bool? IS_IN_DEBT { get; set; }
		public long? LAST_DEPOSIT_TIME_FROM { get; set; }
		public long? LAST_DEPOSIT_TIME_TO { get; set; }
        public bool IS_APPROVE_STORE { get; set; }

        /// <summary>TK-651: true thi chi lay ho so da hoan thanh 100% dich vu ky thuat (co dong duoc dem va khong con dong nao chua hoan thanh).</summary>
        public bool? IS_EXECUTE_SERVICE_DONE { get; set; }

        /// <summary>TK-651: ID cac loai dich vu duoc dem, di kem IS_EXECUTE_SERVICE_DONE.</summary>
        public List<long> EXECUTE_SERVICE_TYPE_IDs { get; set; }

        public HisTreatmentFeeViewFilter()
            : base()
        {
        }
    }
}
