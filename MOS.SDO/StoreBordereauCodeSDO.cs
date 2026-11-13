using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class StoreBordereauCodeSDO
    {
        public long TreatmentId { get; set; }
        public string StoreBordereauCode { get; set; }
        public string StoreBordereauSeedCode { get; set; } //Mã để sinh số lưu trữ bảng kê
        public long? StoreBordereauTime { get; set; } //Thời gian lưu trữ bảng kê
    }
}
