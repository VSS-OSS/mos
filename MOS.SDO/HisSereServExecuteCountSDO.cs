using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// TK-651: so lieu dem dich vu ky thuat cua 1 ho so o 1 trang thai y lenh.
    /// </summary>
    public class HisSereServExecuteCountSDO
    {
        /// <summary>
        /// ID ho so dieu tri.
        /// </summary>
        public long TreatmentId { get; set; }

        /// <summary>
        /// Trang thai y lenh: 1 chua xu ly, 2 dang xu ly, 3 da hoan thanh.
        /// </summary>
        public long ServiceReqSttId { get; set; }

        /// <summary>
        /// So dong dich vu (CountMode = 1).
        /// </summary>
        public long TotalRow { get; set; }

        /// <summary>
        /// Tong so luong (CountMode = 2).
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// So y lenh khac nhau (CountMode = 3).
        /// </summary>
        public long TotalServiceReq { get; set; }
    }
}
