using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class SetFeeAndGatherDataSDO
    {
        public List<long> GatherDatas { get; set; } // danh sach dich vu lay du lieu
        public List<long> Fees { get; set; } // danh sach dich vu tinh chi phi
        public List<long> UnGatherDatas { get; set; } // danh sach dich vu khong lay du lieu
        public List<long> UnFees { get; set; } // danh sach dich vu khong tinh chi phi
    }
}
