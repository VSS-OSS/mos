using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisDispenseConfirmSDO
    {
        public long Id { get; set; }
        public long RequestRoomId { get; set; }
        /// <summary>
        /// Ly do huy (bat buoc khi huy xac nhan bao che cua thang da qua - 60759)
        /// </summary>
        public string CancelReason { get; set; }
    }
}
