
using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisBabyFilter : FilterBase
    {
        public List<long> TREATMENT_IDs { get; set; }
        public List<long> BORN_POSITION_IDs { get; set; }
        public List<long> BORN_TYPE_IDs { get; set; }
        public List<long> BORN_RESULT_IDs { get; set; }
        public List<long> DEPARTMENT_IDs { get; set; }

        public long? TREATMENT_ID { get; set; }
        public long? BORN_POSITION_ID { get; set; }
        public long? BORN_TYPE_ID { get; set; }
        public long? BORN_RESULT_ID { get; set; }
        public long? DEPARTMENT_ID { get; set; }

        /// <summary>
        /// TK-751: treatment created for the baby (HIS_BABY.BABY_TREATMENT_ID)
        /// </summary>
        public long? BABY_TREATMENT_ID { get; set; }
        public List<long> BABY_TREATMENT_IDs { get; set; }
        /// <summary>
        /// TK-751: true = the baby already has a treatment, false = not yet
        /// </summary>
        public bool? HAS_BABY_TREATMENT { get; set; }

        public HisBabyFilter()
            : base()
        {
        }
    }
}
