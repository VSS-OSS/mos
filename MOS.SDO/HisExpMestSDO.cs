using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisExpMestSDO
    {
        public long ReqRoomId { get; set; }
        public long ExpMestId { get; set; }
        public List<long> ExpMestIds { get; set; }
        /// <summary>
        /// Ly do huy (bat buoc khi huy duyet, huy thuc xuat phieu cua thang da qua - 60759)
        /// </summary>
        public string CancelReason { get; set; }

    }
}
