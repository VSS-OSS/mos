using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Du lieu trao doi voi truc dat lich kham iHanoi (DLK Gateway), theo dac ta Swagger cua Gateway.
// Ten property giu nguyen chu hoa/thuong nhu Swagger vi MOS.API serialize JSON theo dung ten C#.
namespace MOS.TDO
{
    public class IHanoiResultCode
    {
        public const string SUCCESS = "00";
        //Loi du lieu nguoi benh
        public const string INVALID_PATIENT = "01";
        //Trung STT
        public const string DUPLICATE_NUM_ORDER = "02";
        public const string ERROR = "99";
    }

    public class IHanoiResultTDO<T>
    {
        public T Data { get; set; }
        public string ResultCode { get; set; }
        public string ResultMessage { get; set; }

        public IHanoiResultTDO()
        {
            ResultCode = IHanoiResultCode.ERROR;
        }
    }

    #region Xac thuc
    public class IHanoiTokenRequestTDO
    {
        public string username { get; set; }
        //Chuoi bam SHA256 cua mat khau
        public string password { get; set; }
        //Mac dinh DOCTOR
        public string module { get; set; }
    }

    public class IHanoiTokenDataTDO
    {
        public string access_token { get; set; }
        //Thoi gian song cua token, tinh bang giay
        public long expires_in { get; set; }
    }

    public class IHanoiPingTDO
    {
        //0: san sang; khac 0: bao tri hoac loi CSDL
        public int status { get; set; }
        public string message { get; set; }
        public string TenBenhVien { get; set; }
        //ISO 8601
        public string serverTime { get; set; }
    }
    #endregion

    #region Request
    //Token co the truyen qua header Authorization: Bearer hoac truong access_token
    public class IHanoiTokenOnlyTDO
    {
        public string access_token { get; set; }
    }

    //Swagger de MaKCBBD kieu integer o request nhung tra ve dang chuoi "01025" nen de string de khong mat so 0 dau
    public class IHanoiDanhMucTongHopRequestTDO : IHanoiTokenOnlyTDO
    {
        public string MaKCBBD { get; set; }
    }

    public class IHanoiPhongKhamRequestTDO : IHanoiTokenOnlyTDO
    {
        public long ServiceID { get; set; }
    }

    public class IHanoiNgayNghiRequestTDO : IHanoiTokenOnlyTDO
    {
        public long RoomID { get; set; }
        public long? ServiceID { get; set; }
        public string MaKCBBD { get; set; }
    }

    public class IHanoiGioKhamRequestTDO : IHanoiTokenOnlyTDO
    {
        public long ServiceID { get; set; }
        public long RoomID { get; set; }
        //yyyyMMdd
        public string NgayKham { get; set; }
        public string MaKCBBD { get; set; }
    }

    public class IHanoiDatLichHenRequestTDO : IHanoiTokenOnlyTDO
    {
        public long ServiceID { get; set; }
        public long RoomID { get; set; }
        //yyyyMMdd
        public string NgayKham { get; set; }
        //HH:mm
        public string GioKham { get; set; }
        //0: HIS tu cap STT nho nhat con trong
        public long SoThuTuKham { get; set; }
        public string PatientName { get; set; }
        public string PatientPhone { get; set; }
        public string CCCD { get; set; }
        public string PatientCode { get; set; }
        //yyyy hoac yyyyMMdd
        public string PatientBirthday { get; set; }
        //1: Nam, 2: Nu
        public long? PatientSex { get; set; }
        public string PatientEmail { get; set; }
        public string PatientAddress { get; set; }
        public string MaTinh { get; set; }
        public string MaXa { get; set; }
        //'BHYT' hoac 'DichVu'
        public string LoaiKham { get; set; }
        public string SoTheBHYT { get; set; }
        public string LyDoKham { get; set; }
        //1: vao thang phong kham; 0: qua quay tiep don
        public long? VaoThangPhongKham { get; set; }
        public long? DoctorID { get; set; }
        public string MaKCBBD { get; set; }
        //Token giu cho noi bo cua Gateway, HIS bo qua
        public string HoldToken { get; set; }
    }

    public class IHanoiHuyLichHenRequestTDO : IHanoiTokenOnlyTDO
    {
        //Chinh la HIS_APPOINTMENT.ID
        public long SoHenKham { get; set; }
        public string CCCD { get; set; }
        public string LyDoHuy { get; set; }
    }
    #endregion

    #region Danh muc
    public class IHanoiServiceTDO
    {
        public long ServiceID { get; set; }
        public string ServiceName { get; set; }
        public decimal? GiaDichVu { get; set; }
        public decimal? GiaBHYT { get; set; }
        public string ChuyenKhoa { get; set; }
    }

    public class IHanoiRoomTDO
    {
        public long RoomID { get; set; }
        public string RoomName { get; set; }
        public string ViTri { get; set; }
        //HH:mm
        public string GioBatDau { get; set; }
        //HH:mm
        public string GioKetThuc { get; set; }
    }

    public class IHanoiRoomDetailTDO
    {
        public long RoomID { get; set; }
        public string RoomName { get; set; }
    }

    public class IHanoiMappingTDO
    {
        public long ServiceID { get; set; }
        public long RoomID { get; set; }
    }

    public class IHanoiHolidayTDO
    {
        public long RoomID { get; set; }
        //yyyyMMdd
        public string NgayNghi { get; set; }
        public string LyDo { get; set; }
    }

    public class IHanoiNgayNghiTDO
    {
        //yyyyMMdd
        public string NgayNghi { get; set; }
        public string LyDo { get; set; }
    }

    public class IHanoiDanhMucTongHopTDO
    {
        public string MaKCBBD { get; set; }
        public List<IHanoiServiceTDO> Services { get; set; }
        public List<IHanoiRoomTDO> Rooms { get; set; }
        public List<IHanoiMappingTDO> Mappings { get; set; }
        public List<IHanoiHolidayTDO> Holidays { get; set; }
    }
    #endregion

    #region Dat lich
    public class IHanoiGioKhamTDO
    {
        public long STTKham { get; set; }
        //HH:mm
        public string ThoiGianKham { get; set; }
        public bool IsBusy { get; set; }
    }

    public class IHanoiDatLichHenDataTDO
    {
        //HIS_APPOINTMENT.ID
        public long SoHenKham { get; set; }
        //Bang SoHenKham, dang chuoi
        public string HisAppointmentId { get; set; }
        public long SoThuTuKham { get; set; }
        public string PatientCode { get; set; }
        public string ThoiGianHenKham { get; set; }
    }

    //Swagger cho phep tra phang hoac trong Data, tra ca 2 de Gateway doc kieu nao cung duoc
    public class IHanoiDatLichHenResultTDO : IHanoiResultTDO<IHanoiDatLichHenDataTDO>
    {
        public long? SoHenKham { get; set; }
        public string HisAppointmentId { get; set; }
        public long? SoThuTuKham { get; set; }
        public string PatientCode { get; set; }
        public string ThoiGianHenKham { get; set; }
    }

    public class IHanoiRoomQueueTDO
    {
        public long RoomID { get; set; }
        public string RoomName { get; set; }
        //STT dang goi, bang 0 neu chua goi
        public long CurrentCallingSTT { get; set; }
    }
    #endregion
}
