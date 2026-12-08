using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class KioskResultTDO<T>
    {
        public T data { get; set; }
        public string code { get; set; }
        public string message { get; set; }
        //thứ tự trang, bắt đầu từ 1
        public long page { get; set; }
        // số lượng item tối đa mỗi trang
        public long pageSize { get; set; }
        // tổng số lượng các trang
        public long count { get; set; }

        public KioskResultTDO()
        {
            code = "404";
        }
    }

    public class KioskBhytTDO
    {
        //* Họ & tên bệnh nhân
        public string HO_TEN { get; set; }
        //Số BHYT
        public string MA_THE_BHYT { get; set; }
        //* Địa chỉ
        public string DIA_CHI { get; set; }
        //Ngày tháng năm sinh. yyyy-MM-dd
        public string NGAY_SINH { get; set; }
        //Giới tính. 1: Nam. 0: Nữ.
        public int GIOI_TINH { get; set; }
        //* Mã cơ sở KBCB nơi người bệnh đăng ký ban đầu ghi trên thẻ BHYT
        public string MA_DKBD { get; set; }
        //* Ghi thời điểm thẻ BHYT bắt đầu có giá trị sử dụng. yyyy-MM-dd
        public string GT_THE_TU { get; set; }
        //* Ghi thời điểm thẻ BHYT hết giá trị sử dụng. yyyy-MM-dd
        public string GT_THE_DEN { get; set; }
        //* Kiểm tra tuyến của Bệnh nhân. 1. Đúng tuyến. 2. Trái tuyến. 3. Thông tuyến
        public string PHAN_TUYEN { get; set; }
        //Mã kết quả kiểm tra API của BHYT
        public string MA_KQ { get; set; }
        //Tên thông tin Kết quả của API BHYT
        public string TEN_KQ { get; set; }
        //Đồng ý tiếp nhận BHYT hay không. 0: Không đồng ý. 1: Đồng ý
        public int TIEP_NHAN_BHYT { get; set; }
    }

    public class KIOSKDANGKYKCB
    {
        public KIOSKTHONGTINBENHNHAN THONG_TIN_BENH_NHAN { get; set; }
        public KIOSKTHONGTINDICHVU THONG_TIN_DICH_VU { get; set; }
        public string ID_LOAI_KHAM { get; set; }
        public string DU_PHONG { get; set; }
        public string SO_GIAY_CHUYEN_TUYEN { get; set; }
        public string MA_BENH_CHUYEN_TUYEN { get; set; }
        public string DON_VI_CHUYEN_TUYEN { get; set; }
        public int? BN_UU_TIEN { get; set; }
        public int? BN_THU_SAU { get; set; }
        public int? DANG_KY_QUA_APP { get; set; }//1: Dang ky qua app (IsRegisterByApp = true). Khong truyen hoac khac 1: false
        //Cac co BN: 1 = danh dau. Khong truyen hoac khac 1: giu nguyen co dang luu cua BN (khong xoa co)
        public int? BN_MAN_TINH { get; set; }//Man tinh: HIS_PATIENT.IS_CHRONIC, HIS_TREATMENT.IS_CHRONIC
        public int? BN_LAO { get; set; }//BN lao: HIS_PATIENT.IS_TUBERCULOSIS
        public int? BN_HIV { get; set; }//BN HIV/AIDS: HIS_PATIENT.IS_HIV, HIS_TREATMENT.IS_HIV
        public int? BN_CAPD { get; set; }//BN CAPD: HIS_PATIENT.IS_CAPD, HIS_TREATMENT.IS_CAPD
    }

    public class KIOSKDANGKYKCBKETQUA
    {
        public KIOSKTHONGTINBENHNHAN THONG_TIN_BENH_NHAN { get; set; }
        public KIOSKTHONGTINTIEPNHAN THONG_TIN_TIEP_NHAN { get; set; }
        public KIOSKTHONGTINDANGKY THONG_TIN_DANG_KY { get; set; }
        public KIOSKTHONGTINTHANHTOAN THONG_TIN_THANH_TOAN { get; set; }
    }

    /// <summary>
    /// Dang ky KCB cho phep dang ky nhieu phong kham / nhieu dich vu trong 1 lan tiep don.
    /// Di vao luong xu ly cua api HisServiceReq/ExamRegister (HisServiceReqExamRegister.Create)
    /// </summary>
    public class KIOSKDANGKYKCBV2
    {
        public KIOSKTHONGTINBENHNHAN THONG_TIN_BENH_NHAN { get; set; }
        //Danh sach phong kham / dich vu can dang ky (toi thieu 1 phan tu)
        public List<KIOSKTHONGTINDICHVU> DANH_SACH_DICH_VU { get; set; }
        public string ID_LOAI_KHAM { get; set; }
        public string DU_PHONG { get; set; }
        public string SO_GIAY_CHUYEN_TUYEN { get; set; }
        public string MA_BENH_CHUYEN_TUYEN { get; set; }
        public string DON_VI_CHUYEN_TUYEN { get; set; }
        public int? BN_UU_TIEN { get; set; }
        public int? BN_THU_SAU { get; set; }
        public int? BN_MAN_TINH { get; set; }//1: Man tinh
        public int? BN_LAO { get; set; }//1: BN lao
        public int? BN_HIV { get; set; }//1: BN HIV/AIDS
        public int? BN_CAPD { get; set; }//1: BN CAPD
    }

    public class KIOSKDANGKYKCBKETQUAV2
    {
        public KIOSKTHONGTINBENHNHAN THONG_TIN_BENH_NHAN { get; set; }
        public KIOSKTHONGTINTIEPNHAN THONG_TIN_TIEP_NHAN { get; set; }
        //Moi phong kham (moi yeu cau dich vu) tra ve 1 phan tu
        public List<KIOSKTHONGTINDANGKY> DANH_SACH_DANG_KY { get; set; }
        public KIOSKTHONGTINTHANHTOAN THONG_TIN_THANH_TOAN { get; set; }
    }

    public class KIOSKTHONGTINBENHNHAN
    {
        public string ID_BN { get; set; }//ID bệnh nhân
        public string MA_BN { get; set; }//* Code bệnh nhân
        public string HO_TEN { get; set; }//Họ & tên bệnh nhân
        public string HO_BN { get; set; }//Họ bệnh nhân
        public string TEN_BN { get; set; }//Tên bệnh nhân
        public string MATINH_CUTRU { get; set; }//ID Tỉnh/Thành phố
        public string MAHUYEN_CU_TRU { get; set; }//ID Quận/Huyện
        public string MAXA_CU_TRU { get; set; }//ID Phường/Xã
        public string MA_DANTOC { get; set; } //Mã dân tộc
        public string MA_QUOCTICH { get; set; }//Mã quốc tịch
        public string MA_NGHE_NGHIEP { get; set; }//Mã nghề nghiệp
        public string DIA_CHI { get; set; }//Địa chỉ
        public string NGAY_SINH { get; set; }//Ngày tháng năm sinh. yyyy-MM-dd
        public int GIOI_TINH { get; set; }//Giới tính. 1: Nam. 2: Nữ. 3: Chưa xác định
        public string NHOM_MAU { get; set; }//Nhóm máu
        public string SO_GTTT { get; set; }//Số CCCD
        public string MA_THE_BHYT { get; set; }//Số BHYT
        public string MA_DKBD { get; set; }// Mã cơ sở KBCB nơi người bệnh đăng ký ban đầu ghi trên thẻ BHYT
        public string GT_THE_TU { get; set; }//Ghi thời điểm thẻ BHYT bắt đầu có giá trị sử dụng. yyyy-MM-dd
        public string GT_THE_DEN { get; set; }//Ghi thời điểm thẻ BHYT hết giá trị sử dụng. yyyy-MM-dd
        public int? MA_DOITUONG_KCB { get; set; }// Ghi mã đối tượng đến KBCB theo Bộ mã DMDC do Bộ trưởng Bộ Y tế ban hành
        public DateTime? NGAY_VAO { get; set; }//Ghi thời điểm người bệnh đến KBCB. yyyy-MM-dd hh:mm:ss
        public string NGAY_VAO_NOI_TRU { get; set; }
        public string LY_DO_VNT { get; set; }
        public string MA_LY_DO_VNT { get; set; }
        public string MA_LOAI_KCB { get; set; } //Ghi mã hình thức KBCB theo Bộ mã DMDC do Bộ trưởng Bộ Y tế ban hành.
        public string MA_CSKCB { get; set; }
        public string NGAY_CAP_GTTT { get; set; }
        public string NOI_CAP_GTTT { get; set; }
        public string ANH_BN_CCCD { get; set; }
        public string NOI_LAM_VIEC { get; set; }
        public string DIA_CHI_LAM_VIEC { get; set; }
        public string DIEN_THOAI { get; set; }//Số điện thoại
        public string EMAIL { get; set; }//EMAIL
        public string MA_DINH_DANH { get; set; }//Mã định danh
        public int? PHAN_TUYEN { get; set; }
        public string MA_KQ { get; set; }
        public string TEN_KQ { get; set; }
        public int? TIEP_NHAN_BHYT { get; set; }
        public string MA_KHUVUC { get; set; }//Ma noi song (khu vuc) tren the BHYT: K1, K2, K3. Luu vao HIS_PATIENT_TYPE_ALTER.LIVE_AREA_CODE

        //Thong tin nguoi nha. Luu vao HIS_PATIENT.RELATIVE_*; voi BN cu chi ghi de khi co truyen gia tri
        public string HO_TEN_NGUOI_NHA { get; set; }//RELATIVE_NAME
        public string QUAN_HE_NGUOI_NHA { get; set; }//RELATIVE_TYPE (vd: Bo, Me, Vo, Chong, Con...)
        public string DIA_CHI_NGUOI_NHA { get; set; }//RELATIVE_ADDRESS
        public string DIEN_THOAI_NGUOI_NHA { get; set; }//RELATIVE_PHONE
        public string CCCD_NGUOI_NHA { get; set; }//RELATIVE_CMND_NUMBER

        public string CS_CAN_NANG { get; set; }
        public string CS_CHIEU_CAO { get; set; }
        public string CS_NHIET_DO { get; set; }
    }

    public class KIOSKTHONGTINDICHVU
    {
        public string ID_KHOA { get; set; }
        public string ID_PHONG_KHAM { get; set; }
        public string TEN_PHONG_KHAM { get; set; }
        public decimal? DON_GIA_PHONG_KHAM { get; set; }
        public string ID_KHUNG_THOI_GIAN { get; set; }
        public string MA_DICH_VU { get; set; }
        //So luong dich vu, khong truyen thi mac dinh la 1
        public decimal? SO_LUONG { get; set; }
    }

    public class KIOSKCHITIETDANGKY
    {
        public string ID_DANG_KY { get; set; }
        public string ID_CHI_TIET_DK { get; set; }
        public string ID_PHONG_KHAM { get; set; }
        public string TEN_PHONG_KHAM { get; set; }
        public string DIACHI_PHONG_KHAM { get; set; }
        public string LOAI_DICH_VU { get; set; }
        public string DON_VI { get; set; }
        public decimal SO_LUONG { get; set; }
        public string DVT { get; set; }
        public decimal DON_GIA { get; set; }
        public long TRANG_THAI { get; set; }
        public short? BN_THU_SAU { get; set; }
    }

    public class KIOSKTHONGTINDANGKY
    {
        public string ID_DANG_KY { get; set; }
        public string MA_DANG_KY { get; set; }
        public string TEN_DANG_KY { get; set; }
        public string NGAY_DANG_KY { get; set; }
        public long TRANG_THAI_DANG_KY { get; set; }
        public decimal DON_GIA_DANG_KY { get; set; }
        public string MO_TA_DANG_KY { get; set; }
        public List<KIOSKCHITIETDANGKY> CHI_TIET_DANG_KY { get; set; }
    }

    public class KIOSKTHONGTINTHANHTOAN
    {
        public string QR_CODE { get; set; }
        public string SO_PHIEU { get; set; }
        public KIOSKTHONGTINTHANHTOAN() { }
        public KIOSKTHONGTINTHANHTOAN(string QR_CODE, string SO_PHIEU)
        {
            this.QR_CODE = QR_CODE;
            this.SO_PHIEU = SO_PHIEU;
        }

    }

    public class KIOSKTHONGTINTIEPNHAN
    {
        public string ID_LK { get; set; }
        public string MA_LK { get; set; }
        public string MA_VV { get; set; }
        public string NGAY_VAO { get; set; }
        public string NGAY_VAO_NOI_TRU { get; set; }
        public string NGAY_RA { get; set; }
        public long TRANG_THAI_LK { get; set; }
        public long STT_LK { get; set; }
    }

    public class KIOSKLOAIKHAM
    {
        public string ID_LOAI_KHAM { get; set; }
        public string TEN_LOAI_KHAM { get; set; }
        public decimal DON_GIA_LOAI_KHAM { get; set; }
        public List<KIOSKKHOA> KHOA { get; set; }
    }

    public class KIOSKPHONGKHAM
    {
        public string MA_KHOA { get; set; }
        public string MA_PHONG_KHAM { get; set; }
        public string TEN_PHONG_KHAM { get; set; }
        public string ID_LOAI_KHAM { get; set; }
        public string ID_NHOM_PHONG_KHAM { get; set; }
        public string MA_NHOM_PHONG_KHAM { get; set; }
        public string TEN_NHOM_PHONG_KHAM { get; set; }
        public string ID_PHONG_KHAM { get; set; }

        public List<KIOSKDICHVU> DICH_VU { get; set; }
    }

    public class KIOSKKHOA
    {
        public string ID_KHOA { get; set; }
        public string MA_KHOA { get; set; }
        public string TEN_KHOA { get; set; }
        public string MA_KHU_VUC { get; set; }
        public string TEN_KHU_VUC { get; set; }
        public List<KIOSKPHONGKHAM> PHONG_KHAM { get; set; }
    }

    public class KIOSKDICHVU
    {
        public string MA_DICH_VU { get; set; }
        public string TEN_DICH_VU { get; set; }
        public decimal DON_GIA_PHONG_KHAM { get; set; }
        public decimal DON_GIA_BHYT { get; set; }
        public decimal DON_GIA_THU_THEM { get; set; }
    }

    public class KIOSKGIADICHVU
    {
        public string MA_DICH_VU { get; set; }
        public string TEN_DICH_VU { get; set; }
        public string DON_GIA_PHONG_KHAM { get; set; }
        public string DON_GIA_BHYT { get; set; }
    }

    public class NGHENGHIEP
    {
        public string MA_NGHENGHIEP { get; set; }
        public string TEN_NGHENGHIEP { get; set; }
    }

    public class KCB_BANDAU
    {
        public string MA_DK_KCB { get; set; }
        public string TEN_DK_KCB { get; set; }
    }

    public class QR_CONFIG_SDO
    {
        public string BANK { get; set; }
        public string VALUE { get; set; }
    }

    public class KIOSK_STATUSPAYMENT_RESULT
    {
        public string SO_PHIEU { get; set; }
        public string TRANG_THAI { get; set; }
        public decimal SO_TIEN { get; set; }
        public string MA_HO_SO { get; set; }

        public KIOSK_STATUSPAYMENT_RESULT() { }
        public KIOSK_STATUSPAYMENT_RESULT(string SO_PHIEU, string TRANG_THAI, decimal SO_TIEN, string MA_HO_SO)
        {
            this.SO_PHIEU = SO_PHIEU;
            this.TRANG_THAI = TRANG_THAI;
            this.SO_TIEN = SO_TIEN;
            this.MA_HO_SO = MA_HO_SO;
        }
    }

    public class KIOSK_QRPAYMENT
    {
        public string SO_PHIEU { get; set; }
        public string MA_HO_SO { get; set; }
        public decimal? SO_TIEN { get; set; }
        public string THOI_GIAN_TT { get; set; }
    }
    public class KIOSK_QRPAYMENT_RESULT
    {
        public string SO_PHIEU { get; set; }
        public string TRANG_THAI_THANH_TOAN { get; set; }
        public string NGAY_THANH_TOAN { get; set; }

        public KIOSK_QRPAYMENT_RESULT() { }
        public KIOSK_QRPAYMENT_RESULT(string SO_PHIEU, string TRANG_THAI_THANH_TOAN, string NGAY_THANH_TOAN)
        {
            this.SO_PHIEU = SO_PHIEU;
            this.TRANG_THAI_THANH_TOAN = TRANG_THAI_THANH_TOAN;
            this.NGAY_THANH_TOAN = NGAY_THANH_TOAN;
        }
    }

    public class KIOSK_PHONGKHAM_COUNTER_RESULT
    {
        public string ID_PHONG_KHAM { get; set; }//ID phòng (ROOM_CODE)
        public string MA_PHONG_KHAM { get; set; }//Mã phòng (ROOM_CODE)
        public string TEN_PHONG_KHAM { get; set; }//Tên phòng khám
        public string MA_KHOA { get; set; }//Mã khoa
        public string TEN_KHOA { get; set; }//Tên khoa
        public string MA_CHI_NHANH { get; set; }//Mã chi nhánh
        public string TEN_CHI_NHANH { get; set; }//Tên chi nhánh
        public decimal? SO_CHO_KHAM { get; set; }//Số bệnh nhân chờ khám (STATUS=CXL), dang xu ly
        public decimal? SO_BN_MOI { get; set; }//Số bệnh nhân chờ khám (STATUS=CXL) -- dap ung cho vien Thai Binh them so cho kham chuan
        public decimal? SO_DA_KHAM { get; set; }//Số bệnh nhân đã khám (STATUS=HT)
        public decimal? TONG_SO_KHAM_HOM_NAY { get; set; }//Tổng số khám hôm nay
        public decimal? STT_HIEN_TAI { get; set; }//Số thứ tự hiện tại
        public short? TRANG_THAI_PHONG { get; set; }//Trạng thái phòng (1=Active, 0=Inactive)
        public short? DANG_TAM_NGUNG { get; set; }//Tạm ngưng (1=Yes, 0=No)
    }
}
