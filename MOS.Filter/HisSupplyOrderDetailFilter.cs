using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisSupplyOrderDetailFilter : FilterBase
    {
        public long? SUPPLY_ORDER_ID { get; set; }
        public List<long> SUPPLY_ORDER_IDs { get; set; }
        public long? MEDICINE_TYPE_ID { get; set; }
        public List<long> MEDICINE_TYPE_IDs { get; set; }
        public long? MATERIAL_TYPE_ID { get; set; }
        public List<long> MATERIAL_TYPE_IDs { get; set; }

        public HisSupplyOrderDetailFilter()
            : base()
        {
        }
    }
}
