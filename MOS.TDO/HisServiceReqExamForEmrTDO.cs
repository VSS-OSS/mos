using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class HisServiceReqExamForEmrTDO
    {
        // Thong tin chung
        public long ServiceReqId { get; set; }
        public string ServiceReqCode { get; set; }
        public string TenDichVuKham { get; set; }
        public long ThoiGianYLenh { get; set; }
        public long? ThoiGianKetThucKham { get; set; }
        public string MaPhongKham { get; set; }
        public string TenPhongKham { get; set; }
        public string MaKhoa { get; set; }
        public string TenKhoa { get; set; }
        public string BacSyKham { get; set; }
        public long TrangThai { get; set; }
        public bool LaCongKhamChinh { get; set; }

        // Hoi benh
        public string LyDoKham { get; set; }
        public string QuaTrinhBenhLy { get; set; }
        public string TienSuBanThan { get; set; }
        public string TienSuGiaDinh { get; set; }
        public string TienSuDiUng { get; set; }

        // Kham lam sang
        public string KhamToanThan { get; set; }
        public string KhamBoPhan { get; set; }
        public string KhamTuanHoan { get; set; }
        public string KhamHoHap { get; set; }
        public string KhamTieuHoa { get; set; }
        public string KhamThanTietNieu { get; set; }
        public string KhamThanKinh { get; set; }
        public string KhamCoXuongKhop { get; set; }
        public string KhamTaiMuiHong { get; set; }
        public string KhamRangHamMat { get; set; }
        public string KhamMat { get; set; }
        public string KhamNoiTiet { get; set; }
        public string KhamTamThan { get; set; }
        public string KhamDinhDuong { get; set; }
        public string KhamVanDong { get; set; }
        public string KhamSanPhuKhoa { get; set; }
        public string KhamDaLieu { get; set; }

        // Ket luan / chan doan
        public string TomTatKetQuaCLS { get; set; }
        public string ChanDoanSoBo { get; set; }
        public string CdChinhMa { get; set; }
        public string CdChinhTen { get; set; }
        public string CdPhuMa { get; set; }
        public string CdPhuTen { get; set; }
        public string PhuongPhapDieuTri { get; set; }
        public string HuongDieuTri { get; set; }
        public string ChuY { get; set; }

        // Dau hieu sinh ton cua cong kham (null neu khong do)
        public HisExamDhstForEmrTDO Dhst { get; set; }
    }

    public class HisExamDhstForEmrTDO
    {
        public long? ThoiGianDo { get; set; }
        public long? Mach { get; set; }
        public decimal? NhietDo { get; set; }
        public long? HuyetApMax { get; set; }
        public long? HuyetApMin { get; set; }
        public decimal? NhipTho { get; set; }
        public decimal? CanNang { get; set; }
        public decimal? ChieuCao { get; set; }
        public decimal? BMI { get; set; }
        public decimal? SPO2 { get; set; }
        public decimal? O2 { get; set; }
        public decimal? FIO2 { get; set; }
        public short? GCS { get; set; }
        public short? AVPU { get; set; }
        public decimal? VongNguc { get; set; }
        public decimal? VongBung { get; set; }
    }
}
