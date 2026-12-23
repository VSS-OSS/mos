using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.Filter
{
    /// <summary>
    /// TK-651: dem so dich vu ky thuat cua tung ho so, theo tung trang danh sach ho so.
    /// </summary>
    public class HisSereServExecuteCountFilter
    {
        /// <summary>
        /// Danh sach ID ho so cua trang dang hien.
        /// </summary>
        public List<long> TREATMENT_IDs { get; set; }

        /// <summary>
        /// Danh sach ID loai dich vu duoc dem (khoa ServiceTypeCodes doi ra ID).
        /// </summary>
        public List<long> SERVICE_TYPE_IDs { get; set; }
    }
}
