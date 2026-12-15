using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Huy thuc nhap kem ly do (api/HisImpMest/CancelImportWithReason, api/HisImpMest/AggrUnimportWithReason - 60759)
    /// </summary>
    public class HisImpMestCancelImportSDO
    {
        public long ImpMestId { get; set; }
        /// <summary>
        /// Ly do huy (bat buoc khi huy thuc nhap phieu cua thang da qua)
        /// </summary>
        public string CancelReason { get; set; }
    }
}
