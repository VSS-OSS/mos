using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Doi tuong dau vao cua API cap nhat huong xu ly dieu phoi CLS.
    /// api/HisServiceReq/UpdateCoordination
    /// </summary>
    public class HisServiceReqUpdateCoordinationSDO
    {
        /// <summary>ID y lenh (HIS_SERVICE_REQ)</summary>
        public long Id { get; set; }
        /// <summary>Noi dung huong giai quyet</summary>
        public string SolutionDes { get; set; }
    }
}
