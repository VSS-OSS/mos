using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Luu ket qua dong bo ket thuc dieu tri CSDL 4750 (do frontend sinh XML + gui cong roi ghi lai)
    /// vao nhom cot CSDL4750_FINISH_* cua HIS_TREATMENT
    /// </summary>
    public class HisTreatmentCsdl4750FinishSDO
    {
        /// <summary>
        /// Id ho so dieu tri (bat buoc)
        /// </summary>
        public long TreatmentId { get; set; }

        /// <summary>
        /// Trang thai: 1=tao file OK, 2=loi tao/gui, 3=gui thanh cong, 4=gui that bai
        /// </summary>
        public long FinishResult { get; set; }

        /// <summary>
        /// Mo ta/thong diep ket qua
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Duong dan file XML tren FSS (tuy chon). Chi cap nhat CSDL4750_FINISH_URL khi co gia tri
        /// </summary>
        public string FinishUrl { get; set; }
    }
}
