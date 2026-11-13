using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisNumOrderBlockSDO
    {
        public long ROOM_TIME_ID { get; set; }
        public string ROOM_TIME_FROM { get; set; }
        public string ROOM_TIME_TO { get; set; }
        public string ROOM_TIME_NAME { get; set; }
        public long DAY { get; set; }
        public string FROM_TIME { get; set; }
        public string TO_TIME { get; set; }
        public long NUM_ORDER { get; set; }
        public long NUM_ORDER_BLOCK_ID { get; set; }
        public short? IS_ISSUED { get; set; }
        //Giu cho khung gio kham (viec 54282)
        public short? IS_HOLDING { get; set; }
        public long? HOLD_EXPIRE_TIME { get; set; }
        public short? IS_MINE { get; set; }
        /// <summary>
        /// Chi dung noi bo de tinh IS_MINE, luon duoc xoa ve null truoc khi tra ra client.
        /// </summary>
        public string HOLD_OWNER { get; set; }
    }
}
