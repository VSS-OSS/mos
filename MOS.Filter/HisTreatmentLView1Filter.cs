
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisTreatmentLView1Filter
    {
        protected static readonly long NEGATIVE_ID = -1;
        public string ORDER_FIELD { get; set; }
        public string ORDER_DIRECTION { get; set; }
        public string KEY_WORD { get; set; }
        public long? ID { get; set; }
        public short? IS_ACTIVE { get; set; }
        public bool? IS_PAUSE { get; set; }
        public string TREATMENT_CODE__EXACT { get; set; }
        public long? LAST_DEPARTMENT_ID { get; set; }
        public long? TDL_TREATMENT_TYPE_ID { get; set; }


        public decimal? TOTAL_HEIN_PRICE_FROM { get; set; }
        public decimal? TOTAL_HEIN_PRICE_TO { get; set; }

        public long? IN_DATE_FROM { get; set; }
        public long? IN_DATE_TO { get; set; }

        /// <summary>
        /// Chi lay ho so thuoc dien thu sau va con no.
        /// Can cu xac dinh dien thu sau theo khoa cau hinh
        /// MOS.HIS_TREATMENT.PAYLATER_WARNING.DETERMINE_OPTION.
        /// </summary>
        public bool? IS_PAYLATER_ONLY { get; set; }

        /// <summary>
        /// Danh sach ma ho so can lay. Dung noi bo sau khi resolve dien thu sau.
        /// </summary>
        public List<long> IDs { get; set; }

        public HisTreatmentLView1Filter()
            : base()
        {
        }
    }
}
