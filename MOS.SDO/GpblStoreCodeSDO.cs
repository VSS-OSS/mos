using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class GpblStoreCodeSDO
    {
        public long seedCodeTime { get; set; } // thời gian lưu trữ
        public string seedCode { get; set; } // số  lưu   trữ
        public long formatOption { get; set; } // giá trị key cấu hình MOS.HIS_SERVICE_REQ.GPBL_STORE_CODE_OPTION
    }
}
