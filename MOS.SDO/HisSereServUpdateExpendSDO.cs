using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Dau vao API api/HisSereServ/UpdateExpend — tich / bo tich hao phi cho 1 dich vu tu man Buong benh
    /// (53745 - Them cot hao phi vao man hinh Buong benh).
    /// </summary>
    public class HisSereServUpdateExpendSDO
    {
        /// <summary>Id dich vu (HIS_SERE_SERV.ID)</summary>
        public long SereServId { get; set; }
        /// <summary>true = tich hao phi; false = bo tich hao phi</summary>
        public bool IsExpend { get; set; }
    }
}
