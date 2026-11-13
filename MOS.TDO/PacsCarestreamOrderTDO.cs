using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    /// <summary>
    /// Trang thai chi dinh gui sang PACS Carestream
    /// </summary>
    public class PacsCarestreamOrderStatus
    {
        public const string NEW = "NEW";
        public const string UPDATE = "UPDATE";
        public const string CANCEL = "CANCEL";
    }

    /// <summary>
    /// Du lieu gui chi dinh sang PACS Carestream: POST /api/neworder
    /// Moi request tuong ung MOT dich vu (HIS_SERE_SERV), khong phai mot y lenh.
    /// </summary>
    public class PacsCarestreamOrderTDO
    {
        /// <summary>Ma chi dinh - varchar(16). Xem CarestreamMapper.MakeOrderCode</summary>
        public string MaChiDinh { get; set; }
        /// <summary>Thoi gian chi dinh, dinh dang yyyyMMddHHmmss</summary>
        public string ThoiGianChiDinh { get; set; }
        public string MaBenhNhan { get; set; }
        public string TenBenhNhan { get; set; }
        /// <summary>Ngay sinh, dinh dang yyyyMMdd</summary>
        public string NgaySinh { get; set; }
        /// <summary>M / F / O</summary>
        public string GioiTinh { get; set; }
        public string DiaChi { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string NoiChiDinh { get; set; }
        public string MaBacSiChiDinh { get; set; }
        public string TenBacSiChiDinh { get; set; }
        public string MaDichVu { get; set; }
        public string TenDichVu { get; set; }
        public string ChanDoan { get; set; }
        /// <summary>Nhom dich vu / may chup: CR, CT, MR, US, XA ... (HIS_PACS_TYPE.PACS_TYPE_CODE)</summary>
        public string NhomDichVu { get; set; }
        /// <summary>NEW / UPDATE / CANCEL</summary>
        public string TrangThai { get; set; }
    }
}
