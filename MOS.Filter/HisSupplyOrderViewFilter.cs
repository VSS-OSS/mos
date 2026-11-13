using System.Collections.Generic;
namespace MOS.Filter
{
    public class HisSupplyOrderViewFilter : FilterBase
    {
        public long? MEDI_STOCK_ID { get; set; }
        public List<long> MEDI_STOCK_IDs { get; set; }
        public long? SUPPLIER_ID { get; set; }
        public List<long> SUPPLIER_IDs { get; set; }
        public short? SUPPLY_ORDER_STT { get; set; }
        public List<short> SUPPLY_ORDER_STTs { get; set; }
        public List<short> MAIL_STTs { get; set; }
        /// <summary>
        /// true: chua gui thu lan nao (MAIL_STT trong)
        /// </summary>
        public bool? HAS_MAIL_STT { get; set; }
        public long? ORDER_TIME_FROM { get; set; }
        public long? ORDER_TIME_TO { get; set; }
        public string SUPPLY_ORDER_CODE__EXACT { get; set; }

        public HisSupplyOrderViewFilter()
            : base()
        {
        }
    }
}
