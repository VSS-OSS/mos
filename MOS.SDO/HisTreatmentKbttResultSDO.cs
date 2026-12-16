using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Ket qua khai bao luu tru (KBTT) len he thong Bo Cong an cua mot ho so
    /// (man Tiep nhan vao buong va man Danh sach khai bao luu tru goi api/HisTreatment/UpdateKbttResult)
    /// </summary>
    public class HisTreatmentKbttResultSDO
    {
        /// <summary>
        /// ID cua HIS_TREATMENT
        /// </summary>
        public long TreatmentId { get; set; }

        /// <summary>
        /// Khai bao thanh cong hay khong
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Ly do loi (loi tu kiem tra truoc khi gui hoac thong bao Bo Cong an tra ve), chi dung khi loi
        /// </summary>
        public string Description { get; set; }
    }
}
