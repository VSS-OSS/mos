using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Dau vao API api/HisSereServ/UpdateNurseExecute — dieu duong buong benh danh dau / go dau
    /// "da thuc hien y lenh" cho tung dich vu can lam sang (PTTK_XXXXX_Thuc_Hien_Y_Lenh_CLS_Man_Hinh_Buong_Benh).
    /// </summary>
    public class HisSereServNurseExecuteSDO
    {
        /// <summary>Id dich vu trong y lenh (HIS_SERE_SERV.ID)</summary>
        public long SereServId { get; set; }
        /// <summary>true = danh dau da thuc hien; false = go dau (xoa ca thoi gian, nguoi danh dau)</summary>
        public bool IsExecuted { get; set; }
        /// <summary>Thoi gian thuc hien yyyyMMddHHmmss — bat buoc khi IsExecuted = true</summary>
        public long? ExecuteTime { get; set; }
    }
}
