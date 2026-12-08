using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Dieu chinh loai nhap (Dau ky <-> Khac) va nguon nhap cua phieu nhap da thuc nhap
    /// </summary>
    public class HisImpMestUpdateTypeSDO
    {
        public long ImpMestId { get; set; }
        public long RequestRoomId { get; set; }
        public long ImpMestTypeId { get; set; }
        public long? ImpSourceId { get; set; }
    }
}
