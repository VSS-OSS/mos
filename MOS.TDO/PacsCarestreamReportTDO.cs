using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    /// <summary>
    /// Du lieu gui ket qua doc phim sang PACS Carestream: POST /api/newreport
    /// Bac si doc phim nhap ket qua tren HIS, HIS day sang PACS luu kem ca chup.
    /// </summary>
    public class PacsCarestreamReportTDO
    {
        public string MaChiDinh { get; set; }
        public string MaBenhNhan { get; set; }
        public string MaBSDocPhim { get; set; }
        public string TenBSDocPhim { get; set; }
        /// <summary>Ngay tra ket qua, dinh dang yyyyMMddHHmmss</summary>
        public string NgayKQ { get; set; }
        public string MoTa { get; set; }
        public string KetLuan { get; set; }
        public string GhiChu { get; set; }
        /// <summary>
        /// File PDF ket qua (uu tien ban da ky so) ma hoa base64.
        /// TUYET DOI khong ghi gia tri nay ra log.
        /// </summary>
        public string KQ_Base64 { get; set; }
    }
}
