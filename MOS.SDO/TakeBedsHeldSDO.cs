using System;
using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Dau vao api/HisBedLog/TakeBedsHeld: lay benh nhan dang giu giuong theo danh sach giuong hoac danh sach ho so.
    /// Can it nhat mot trong hai danh sach.
    /// </summary>
    public class TakeBedsHeldSDO
    {
        public List<long> BedIds { get; set; }
        public List<long> TreatmentIds { get; set; }
    }
}
