using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    /// <summary>
    /// Room catalog item sent to LABCONN (TK-270). Codes carry the LABCONN prefixes so they match
    /// RequestRoomCode / RequestDepartmentCode in the test service request data.
    /// </summary>
    public class HisRoomTDO
    {
        public string RoomCode { get; set; }
        public string RoomName { get; set; }
        public string DepartmentCode { get; set; }
        public short? IsActive { get; set; }
    }
}