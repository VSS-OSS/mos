using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class PharmacyCashierExpCancelSDO
    {
        public string ExpMestCode { get; set; }
        public long WorkingRoomId { get; set; }
        /// <summary>
        /// Ly do huy (bat buoc khi huy phieu cua thang da qua - 60759)
        /// </summary>
        public string CancelReason { get; set; }
    }
}
