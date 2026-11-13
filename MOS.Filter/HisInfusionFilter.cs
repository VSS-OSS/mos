using System;
using System.Collections.Generic;
using System.Text;

namespace MOS.Filter
{
    public class HisInfusionFilter : FilterBase
    {
        public List<long> INFUSION_SUM_IDs { get; set; }
        public List<long> MEDICINE_IDs { get; set; }
        public long? INFUSION_SUM_ID { get; set; }
        public long? MEDICINE_ID { get; set; }
        /// <summary>
        /// Truong sap xep (mac dinh: MODIFY_TIME)
        /// </summary>
        public string ORDER_FIELD1 { get; set; }
        /// <summary>
        /// Chieu sap xep (DESC/ASC, mac dinh DESC)
        /// </summary>
        public string ORDER_DIRECTION1 { get; set; }

        public HisInfusionFilter()
            : base()
        {
        }
    }
}
