
namespace MOS.Filter
{
    public class HisDepartmentExpeMatyViewFilter : FilterBase
    {
        public long? DEPARTMENT_ID { get; set; }
        public long? MATERIAL_ID { get; set; }
        public long? MEDI_STOCK_ID { get; set; }

        public HisDepartmentExpeMatyViewFilter()
            : base()
        {
        }
    }
}
