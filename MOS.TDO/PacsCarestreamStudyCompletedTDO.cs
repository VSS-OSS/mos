using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    /// <summary>
    /// Du lieu PACS Carestream gui vao HIS khi ca chup hoan thanh: POST /api/studycompleted
    ///
    /// Ban tin nay bao "DA CHUP XONG", chua co ket qua doc phim.
    /// Link xem anh KHONG bat buoc: HIS tu sinh link da ma hoa qua EncryptQSSecure
    /// khi nguoi dung bam xem anh. PACS co gui kem Link thi HIS luu lam du phong.
    /// </summary>
    public class PacsCarestreamStudyCompletedTDO
    {
        public string MaChiDinh { get; set; }
        public string MaBenhNhan { get; set; }

        /// <summary>
        /// Thoi gian hoan thanh ca chup, dinh dang yyyyMMddHHmmss.
        /// Tai lieu tich hop ghi mau du lieu la "ThoiGianChup" nhung bang dien giai lai ghi "NgayKQ".
        /// Nhan CA HAI ten de khong phu thuoc ket qua dam phan - xem GetThoiGianChup().
        /// </summary>
        public string ThoiGianChup { get; set; }

        /// <summary>
        /// Ten thay the cua ThoiGianChup theo bang dien giai trong tai lieu tich hop.
        /// </summary>
        public string NgayKQ { get; set; }

        /// <summary>
        /// Link xem anh do PACS sinh (Vue Motion urltoken). KHONG bat buoc.
        /// Co thi HIS luu nguyen van (khong encode lai) de dung khi khong goi duoc EncryptQSSecure.
        /// </summary>
        public string Link { get; set; }

        /// <summary>
        /// Lay thoi gian chup, uu tien ThoiGianChup roi den NgayKQ.
        /// Tra ve null neu khong parse duoc sang yyyyMMddHHmmss.
        /// </summary>
        public long? GetThoiGianChup()
        {
            string value = !String.IsNullOrWhiteSpace(this.ThoiGianChup) ? this.ThoiGianChup : this.NgayKQ;
            if (String.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            long result = 0;
            if (long.TryParse(value.Trim(), out result) && result > 0)
            {
                return result;
            }
            return null;
        }
    }
}
