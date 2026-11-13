using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class HDBankResultTDO<T>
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

        public HDBankResultTDO()
        {
            code = "404";
        }
    }

    public class BankBhytTDO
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

    public class DANGKYKCB
    {
        public THONGTINBENHNHAN THONG_TIN_BENH_NHAN { get; set; }
        public THONGTINDICHVU THONG_TIN_DICH_VU { get; set; }
        public string ID_LOAI_KHAM { get; set; }
        public string DU_PHONG { get; set; }
        public string SO_GIAY_CHUYEN_TUYEN { get; set; }
        public string MA_BENH_CHUYEN_TUYEN { get; set; }
        public string DON_VI_CHUYEN_TUYEN { get; set; }
    }

    public class DANGKYKCBKETQUA
    {
        public THONGTINBENHNHAN THONG_TIN_BENH_NHAN { get; set; }
        public THONGTINTIEPNHAN THONG_TIN_TIEP_NHAN { get; set; }
        public THONGTINDANGKY THONG_TIN_DANG_KY { get; set; }
    }

    public class THONGTINBENHNHAN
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
        public string NGAY_VAO { get; set; }//Ghi thời điểm người bệnh đến KBCB. yyyy-MM-dd hh:mm:ss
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
    }

    public class THONGTINDICHVU
    {
        public string ID_KHOA { get; set; }
        public string ID_PHONG_KHAM { get; set; }
        public string TEN_PHONG_KHAM { get; set; }
        public decimal DON_GIA_PHONG_KHAM { get; set; }
        public string ID_KHUNG_THOI_GIAN { get; set; }
    }

    public class CHITIETDANGKY
    {
        public string ID_DANG_KY { get; set; }
        public string ID_CHI_TIET_DK { get; set; }
        public string ID_PHONG_KHAM { get; set; }
        public string TEN_PHONG_KHAM { get; set; }
        public string LOAI_DICH_VU { get; set; }
        public string DON_VI { get; set; }
        public decimal SO_LUONG { get; set; }
        public string DVT { get; set; }
        public decimal DON_GIA { get; set; }
        public long TRANG_THAI { get; set; }
    }

    public class THONGTINDANGKY
    {
        public string ID_DANG_KY { get; set; }
        public string MA_DANG_KY { get; set; }
        public string TEN_DANG_KY { get; set; }
        public string NGAY_DANG_KY { get; set; }
        public long TRANG_THAI_DANG_KY { get; set; }
        public decimal DON_GIA_DANG_KY { get; set; }
        public string MO_TA_DANG_KY { get; set; }
        public List<CHITIETDANGKY> CHI_TIET_DANG_KY { get; set; }
    }


    public class THONGTINTIEPNHAN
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

    public class LOAIKHAM
    {
        public string ID_LOAI_KHAM { get; set; }
        public string TEN_LOAI_KHAM { get; set; }
        public decimal DON_GIA_LOAI_KHAM { get; set; }
        public List<KHOA> KHOA { get; set; }
    }

    public class PHONGKHAM
    {
        public string MA_KHOA { get; set; }
        public string MA_PHONG_KHAM { get; set; }
        public string TEN_PHONG_KHAM { get; set; }
        public string ID_LOAI_KHAM { get; set; }
        public string ID_NHOM_PHONG_KHAM { get; set; }
        public string MA_NHOM_PHONG_KHAM { get; set; }
        public string TEN_NHOM_PHONG_KHAM { get; set; }
        public string ID_PHONG_KHAM { get; set; }
        public decimal DON_GIA_PHONG_KHAM { get; set; }
        public decimal DON_GIA_BHYT { get; set; }
        public decimal DON_GIA_THU_THEM { get; set; }
    }

    public class KHOA
    {
        public string ID_KHOA { get; set; }
        public string MA_KHOA { get; set; }
        public string TEN_KHOA { get; set; }
        public string MA_KHU_VUC { get; set; }
        public string TEN_KHU_VUC { get; set; }
        public List<PHONGKHAM> PHONG_KHAM { get; set; }
    }


}
