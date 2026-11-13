
namespace MOS.Filter
{
    public class HisMestRoomViewFilter : FilterBase
    {
        public long? MEDI_STOCK_ID { get; set; }
        public long? ROOM_ID { get; set; }
        //Loc theo loai kho (nullable, backward compatible). Khi = 1: chi lay kho tuong ung
        public short? IS_CABINET { get; set; }//Tu truc
        public short? IS_TREATMENT_STOCK { get; set; }//Kho dieu tri
        public short? IS_OUTPATIENT_STOCK { get; set; }//Kho ngoai tru

        public HisMestRoomViewFilter()
            : base()
        {
        }
    }
}
