using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    /// <summary>
    /// Ket qua tu dong xuat XML cua mot ho so khi benh nhan vao khoa dieu tri du 48 gio
    /// (man hinh Xuat XML 130 goi api/HisTreatment/UpdateXml48hResult)
    /// </summary>
    public class HisTreatmentXml48hResultSDO
    {
        /// <summary>
        /// ID cua HIS_TREATMENT
        /// </summary>
        public long TreatmentId { get; set; }

        /// <summary>
        /// Xuat file thanh cong hay khong
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Duong dan day du cua file da ghi, chi dung khi xuat thanh cong
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// Ly do loi, chi dung khi xuat loi
        /// </summary>
        public string Description { get; set; }
    }
}
