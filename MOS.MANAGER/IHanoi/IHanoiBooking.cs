using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisAppointment;
using MOS.MANAGER.HisNumOrderIssue;
using MOS.TDO;
using MOS.UTILITY;
using SDA.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace MOS.MANAGER.IHanoi
{
    /// <summary>Dong doc bang SQL: so lon nhat da bat dau kham cua phong (GetSTTDangKham).</summary>
    public class IHanoiRoomNumOrderRaw
    {
        public long EXECUTE_ROOM_ID { get; set; }
        public long NUM_ORDER { get; set; }
    }

    /// <summary>
    /// DatLichHen (vCong 62017): kiem tra du lieu -> chon so -> tao HIS_NUM_ORDER_ISSUE (dat that,
    /// HOLD_CHANNEL = IHANOI) -> tao HIS_APPOINTMENT. MOS khong co transaction: tao lich hen loi thi xoa dong cap so.
    /// Ma loi: 01 du lieu nguoi benh / phong / ngay; 02 trung STT (so da co nguoi dat hoac dam UK1).
    /// </summary>
    class IHanoiBooking : BusinessBase
    {
        private const short REGISTER_SOURCE__IHANOI = 2;
        private const string LOAI_KHAM__BHYT = "BHYT";
        private const string SQL_PATIENT_BY_CCCD = "SELECT * FROM HIS_PATIENT WHERE IS_ACTIVE = 1 AND CCCD_NUMBER = :param0 ORDER BY ID DESC";

        internal IHanoiBooking(CommonParam param)
            : base(param)
        {
        }

        internal IHanoiDatLichHenResultTDO DatLichHen(IHanoiDatLichHenRequestTDO data)
        {
            //1. Kiem tra du lieu vao
            DateTime date;
            long dob;
            bool isHasNotDayDob;
            long genderId;
            string message = this.Validate(data, out date, out dob, out isHasNotDayDob, out genderId);
            if (message != null)
            {
                return Fail(IHanoiResultCode.INVALID_PATIENT, message);
            }

            IHanoiCatalog catalog = new IHanoiCatalog(param);
            if (catalog.GetRoom(data.RoomID) == null)
            {
                return Fail(IHanoiResultCode.INVALID_PATIENT, "Phòng không nhận đặt lịch online");
            }
            if (!catalog.IsMapped(data.ServiceID, data.RoomID))
            {
                return Fail(IHanoiResultCode.INVALID_PATIENT, "Phòng không thực hiện dịch vụ đã chọn");
            }
            string closedReason = catalog.GetClosedReason(data.RoomID, date);
            if (closedReason != null)
            {
                return Fail(IHanoiResultCode.INVALID_PATIENT, "Ngày khám là ngày nghỉ: " + closedReason);
            }

            //2. Chon so
            List<IHanoiSlot> slots = catalog.GetSlots(data.RoomID, date);
            IHanoiSlot slot;
            if (data.SoThuTuKham == 0)
            {
                //HIS tu cap: so trong nho nhat tu khung GioKham tro di
                long gioKham = ParseHourMinute(data.GioKham).Value;
                slot = slots.Where(o => !o.IsBusy && o.FromTime >= gioKham).OrderBy(o => o.Block.NUM_ORDER).FirstOrDefault();
                if (slot == null)
                {
                    return Fail(IHanoiResultCode.DUPLICATE_NUM_ORDER, "Đã hết số trống từ " + data.GioKham.Trim() + " trong ngày khám");
                }
            }
            else
            {
                slot = slots.FirstOrDefault(o => o.Block.NUM_ORDER == data.SoThuTuKham);
                if (slot == null)
                {
                    return Fail(IHanoiResultCode.INVALID_PATIENT, "Phòng không có số thứ tự " + data.SoThuTuKham + " trong ngày khám");
                }
                if (slot.IsBusy)
                {
                    return Fail(IHanoiResultCode.DUPLICATE_NUM_ORDER, "Số thứ tự " + data.SoThuTuKham + " đã có người đặt");
                }
            }

            //3. Tao dong cap so (dat that). Dam UK1 = co nguoi vua dat cung luc
            long issueDate = IHanoiCatalog.ToDateNumber(date);
            new HisNumOrderIssueHoldUtil(param).DeleteExpiredHold(slot.Block.NUM_ORDER_BLOCK_ID, issueDate);
            HIS_NUM_ORDER_ISSUE issue = new HIS_NUM_ORDER_ISSUE();
            issue.NUM_ORDER_BLOCK_ID = slot.Block.NUM_ORDER_BLOCK_ID;
            issue.ISSUE_DATE = issueDate;
            issue.HOLD_OWNER = IHanoiSlot.HOLD_OWNER;
            issue.HOLD_CHANNEL = IHanoiSlot.HOLD_OWNER;
            HisNumOrderIssueCreate issueCreate = new HisNumOrderIssueCreate(new CommonParam());
            if (!issueCreate.Create(issue))
            {
                LogSystem.Warn("IHanoi: khong tao duoc dong cap so (co the dam UK1). Block: " + issue.NUM_ORDER_BLOCK_ID + ", ngay: " + issueDate);
                return Fail(IHanoiResultCode.DUPLICATE_NUM_ORDER, "Số thứ tự " + slot.Block.NUM_ORDER + " đã có người đặt");
            }

            //4. Tao lich hen
            HIS_PATIENT patient = this.FindPatientByCccd(data.CCCD.Trim());
            HIS_APPOINTMENT appointment = this.MakeAppointment(data, date, dob, isHasNotDayDob, genderId, slot, issue, patient);
            if (!new HisAppointmentCreate(param).Create(appointment))
            {
                //5. Rollback thu cong
                issueCreate.RollbackData();
                throw new Exception("IHanoi: tao HIS_APPOINTMENT that bai, da xoa dong cap so " + issue.ID);
            }

            //6. Ket qua: tra ca dang phang va trong Data
            IHanoiDatLichHenDataTDO tdo = new IHanoiDatLichHenDataTDO();
            tdo.SoHenKham = appointment.ID;
            tdo.HisAppointmentId = appointment.ID.ToString();
            tdo.SoThuTuKham = slot.Block.NUM_ORDER;
            tdo.PatientCode = patient != null ? patient.PATIENT_CODE : null;
            tdo.ThoiGianHenKham = date.ToString("yyyyMMdd") + " " + IHanoiCatalog.ToHourMinute(slot.FromTime);

            IHanoiDatLichHenResultTDO result = new IHanoiDatLichHenResultTDO();
            result.Data = tdo;
            result.SoHenKham = tdo.SoHenKham;
            result.HisAppointmentId = tdo.HisAppointmentId;
            result.SoThuTuKham = tdo.SoThuTuKham;
            result.PatientCode = tdo.PatientCode;
            result.ThoiGianHenKham = tdo.ThoiGianHenKham;
            result.ResultCode = IHanoiResultCode.SUCCESS;
            result.ResultMessage = "Đặt lịch khám thành công";
            return result;
        }

        /// <summary>Tra ve thong bao loi (ma 01), null = hop le.</summary>
        private string Validate(IHanoiDatLichHenRequestTDO data, out DateTime date, out long dob, out bool isHasNotDayDob, out long genderId)
        {
            date = DateTime.MinValue;
            dob = 0;
            isHasNotDayDob = false;
            genderId = 0;
            if (data == null) return "Thiếu dữ liệu đặt lịch";

            List<string> missing = new List<string>();
            if (data.ServiceID <= 0) missing.Add("ServiceID");
            if (data.RoomID <= 0) missing.Add("RoomID");
            if (String.IsNullOrWhiteSpace(data.NgayKham)) missing.Add("NgayKham");
            if (String.IsNullOrWhiteSpace(data.GioKham)) missing.Add("GioKham");
            if (data.SoThuTuKham < 0) missing.Add("SoThuTuKham");
            if (String.IsNullOrWhiteSpace(data.PatientName)) missing.Add("PatientName");
            if (String.IsNullOrWhiteSpace(data.PatientPhone)) missing.Add("PatientPhone");
            if (String.IsNullOrWhiteSpace(data.CCCD)) missing.Add("CCCD");
            //HIS_APPOINTMENT bat buoc ngay sinh va gioi tinh
            if (String.IsNullOrWhiteSpace(data.PatientBirthday)) missing.Add("PatientBirthday");
            if (!data.PatientSex.HasValue) missing.Add("PatientSex");
            if (missing.Count > 0) return "Thiếu thông tin bắt buộc: " + String.Join(", ", missing);

            if (!DateTime.TryParseExact(data.NgayKham.Trim(), "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return "NgayKham không đúng định dạng yyyyMMdd";
            }
            if (!ParseHourMinute(data.GioKham).HasValue)
            {
                return "GioKham không đúng định dạng HH:mm";
            }
            if (date < DateTime.Today || date > DateTime.Today.AddDays(HisIHanoiCFG.MAX_BOOKING_DAYS))
            {
                return "Ngày khám phải từ hôm nay đến " + DateTime.Today.AddDays(HisIHanoiCFG.MAX_BOOKING_DAYS).ToString("dd/MM/yyyy");
            }

            string birthday = data.PatientBirthday.Trim();
            DateTime dobDate = DateTime.MinValue;
            if (birthday.Length == 4 && DateTime.TryParseExact(birthday + "0101", "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dobDate))
            {
                isHasNotDayDob = true;
            }
            else if (!(birthday.Length == 8 && DateTime.TryParseExact(birthday, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dobDate)))
            {
                return "PatientBirthday phải có dạng yyyy hoặc yyyyMMdd";
            }
            if (dobDate > DateTime.Today)
            {
                return "PatientBirthday lớn hơn ngày hiện tại";
            }
            dob = IHanoiCatalog.ToDateNumber(dobDate);

            if (data.PatientSex == 1) genderId = IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__MALE;
            else if (data.PatientSex == 2) genderId = IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__FEMALE;
            else return "PatientSex phải là 1 (Nam) hoặc 2 (Nữ)";

            if (LOAI_KHAM__BHYT.Equals((data.LoaiKham ?? "").Trim(), StringComparison.OrdinalIgnoreCase)
                && String.IsNullOrWhiteSpace(data.SoTheBHYT))
            {
                return "Khám BHYT phải có SoTheBHYT";
            }
            return null;
        }

        private HIS_APPOINTMENT MakeAppointment(IHanoiDatLichHenRequestTDO data, DateTime date, long dob, bool isHasNotDayDob, long genderId, IHanoiSlot slot, HIS_NUM_ORDER_ISSUE issue, HIS_PATIENT patient)
        {
            HIS_APPOINTMENT appointment = new HIS_APPOINTMENT();
            //Tach ho ten giong HisAppointmentRegister
            string fullName = data.PatientName.Trim();
            int idx = fullName.LastIndexOf(' ');
            if (idx > 0)
            {
                appointment.LAST_NAME = fullName.Substring(0, idx).Trim().ToUpper();
                appointment.FIRST_NAME = fullName.Substring(idx + 1).Trim().ToUpper();
            }
            else
            {
                appointment.FIRST_NAME = fullName.ToUpper();
            }
            appointment.APPOINTMENT_DATE = IHanoiCatalog.ToDateNumber(date);
            appointment.APPOINTMENT_TIME = appointment.APPOINTMENT_DATE + slot.FromTime;
            appointment.GENDER_ID = genderId;
            appointment.DOB = dob;
            appointment.IS_HAS_NOT_DAY_DOB = isHasNotDayDob ? (short?)Constant.IS_TRUE : null;
            appointment.ADDRESS = Trim(data.PatientAddress);
            appointment.PHONE = data.PatientPhone.Trim();
            appointment.MOBILE = appointment.PHONE;
            appointment.EMAIL = Trim(data.PatientEmail);
            appointment.SYMPTOM = Trim(data.LyDoKham);
            appointment.STATUS = HisAppointmentCFG.HIS_APPOINTMENT_STT_REQUEST;
            appointment.CCCD_NUMBER = data.CCCD.Trim();
            appointment.REGISTER_SOURCE = REGISTER_SOURCE__IHANOI;
            appointment.EXAM_SERVICE_ID = data.ServiceID;
            appointment.EXAM_ROOM_ID = data.RoomID;
            appointment.NUM_ORDER = slot.Block.NUM_ORDER;
            appointment.NUM_ORDER_ISSUE_ID = issue.ID;
            appointment.PATIENT_ID = patient != null ? (long?)patient.ID : null;
            if (LOAI_KHAM__BHYT.Equals((data.LoaiKham ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
            {
                appointment.IS_HEIN = Constant.IS_TRUE;
                appointment.HEIN_CARD_NUMBER = data.SoTheBHYT.Trim().ToUpper();
            }

            if (!String.IsNullOrWhiteSpace(data.MaTinh))
            {
                SDA_PROVINCE province = (SdaCFG.PROVINCE_DATA ?? new List<SDA_PROVINCE>())
                    .FirstOrDefault(o => o.PROVINCE_CODE == data.MaTinh.Trim() && o.IS_ACTIVE == 1 && o.IS_DELETE == 0);
                appointment.PROVINCE_CODE = province != null ? province.PROVINCE_CODE : data.MaTinh.Trim();
                appointment.PROVINCE_NAME = province != null ? province.PROVINCE_NAME : null;
            }
            if (!String.IsNullOrWhiteSpace(data.MaXa))
            {
                SDA_COMMUNE commune = (SdaCFG.COMMUNE_DATA ?? new List<SDA_COMMUNE>())
                    .FirstOrDefault(o => o.COMMUNE_CODE == data.MaXa.Trim() && o.IS_ACTIVE == 1 && o.IS_DELETE == 0);
                appointment.COMMUNE_CODE = commune != null ? commune.COMMUNE_CODE : data.MaXa.Trim();
                appointment.COMMUNE_NAME = commune != null ? commune.COMMUNE_NAME : null;
            }
            return appointment;
        }

        /// <summary>Benh nhan cu theo CCCD (lay ban ghi moi nhat). Khong tim thay thi Duyet kham tao moi.</summary>
        private HIS_PATIENT FindPatientByCccd(string cccd)
        {
            try
            {
                List<HIS_PATIENT> patients = DAOWorker.SqlDAO.GetSql<HIS_PATIENT>(SQL_PATIENT_BY_CCCD, cccd);
                return patients != null ? patients.FirstOrDefault() : null;
            }
            catch (Exception ex)
            {
                //Khong tim duoc benh nhan cu khong lam hong viec dat lich
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>"07:30" / "0730" -> 73000 (HHmmss).</summary>
        private static long? ParseHourMinute(string value)
        {
            DateTime time;
            if (String.IsNullOrWhiteSpace(value)) return null;
            if (DateTime.TryParseExact(value.Trim(), new string[] { "HH:mm", "H:mm", "HHmm" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out time))
            {
                return time.Hour * 10000 + time.Minute * 100;
            }
            return null;
        }

        private static string Trim(string value)
        {
            return String.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static IHanoiDatLichHenResultTDO Fail(string code, string message)
        {
            return new IHanoiDatLichHenResultTDO { ResultCode = code, ResultMessage = message };
        }
    }
}
