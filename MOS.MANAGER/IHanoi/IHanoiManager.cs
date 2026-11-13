using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisAppointment;
using MOS.MANAGER.HisNumOrderIssue;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace MOS.MANAGER.IHanoi
{
    /// <summary>
    /// API cho truc dat lich kham iHanoi - DLK Gateway goi (vCong 62017, dac ta Swagger cua Gateway).
    /// Loi nghiep vu va loi xac thuc: ResultCode khac "00" kem ResultMessage.
    /// </summary>
    public class IHanoiManager : BusinessBase
    {
        private const string SQL_PING = "SELECT 1 FROM DUAL";

        public IHanoiManager()
            : base()
        {
        }

        public IHanoiManager(CommonParam param)
            : base(param)
        {
        }

        public IHanoiResultTDO<List<IHanoiTokenDataTDO>> TakeToken(IHanoiTokenRequestTDO data)
        {
            IHanoiResultTDO<List<IHanoiTokenDataTDO>> result = new IHanoiResultTDO<List<IHanoiTokenDataTDO>>();
            string username = HisIHanoiCFG.USERNAME;
            string password = HisIHanoiCFG.PASSWORD_SHA256;
            if (String.IsNullOrEmpty(username) || String.IsNullOrEmpty(password) || String.IsNullOrEmpty(HisIHanoiCFG.TOKEN_SECRET))
            {
                LogSystem.Warn("IHanoi: chua cau hinh MOS.IHANOI.Username/PasswordSha256/TokenSecret trong Web.config");
                result.ResultMessage = "HIS chưa cấu hình tài khoản kết nối iHanoi";
                return result;
            }
            //Chuoi hex SHA256 khong phan biet hoa thuong
            if (data == null || data.username != username
                || !IHanoiToken.FixedTimeEquals(password.ToUpperInvariant(), (data.password ?? "").Trim().ToUpperInvariant()))
            {
                result.ResultMessage = "Sai tên đăng nhập hoặc mật khẩu";
                return result;
            }
            long expireSeconds = HisIHanoiCFG.TOKEN_EXPIRE_SECONDS;
            result.Data = new List<IHanoiTokenDataTDO>
            {
                new IHanoiTokenDataTDO { access_token = IHanoiToken.Create(username, expireSeconds), expires_in = expireSeconds }
            };
            result.ResultCode = IHanoiResultCode.SUCCESS;
            return result;
        }

        public bool IsValidToken(string token)
        {
            return IHanoiToken.IsValid(token);
        }

        public IHanoiResultTDO<IHanoiDanhMucTongHopTDO> GetDanhMucTongHop(IHanoiDanhMucTongHopRequestTDO data)
        {
            IHanoiCatalog catalog = new IHanoiCatalog(param);
            IHanoiDanhMucTongHopTDO tdo = new IHanoiDanhMucTongHopTDO();
            //Ma KCB cua co so lay theo phong; khong co thi tra lai ma Gateway gui len
            tdo.MaKCBBD = catalog.Rooms.Select(o => o.HEIN_MEDI_ORG_CODE).FirstOrDefault(o => !String.IsNullOrWhiteSpace(o))
                ?? (data != null ? data.MaKCBBD : null);
            tdo.Services = catalog.Services;
            tdo.Rooms = catalog.Rooms.Select(o => catalog.ToRoomTDO(o)).ToList();
            tdo.Mappings = catalog.ServiceRooms.Select(o => new IHanoiMappingTDO { ServiceID = o.SERVICE_ID, RoomID = o.ROOM_ID }).ToList();
            tdo.Holidays = new List<IHanoiHolidayTDO>();
            foreach (V_HIS_ROOM room in catalog.Rooms)
            {
                tdo.Holidays.AddRange(catalog.GetNgayNghi(room.ID)
                    .Select(o => new IHanoiHolidayTDO { RoomID = room.ID, NgayNghi = o.NgayNghi, LyDo = o.LyDo }));
            }
            return Success(tdo);
        }

        public IHanoiResultTDO<List<IHanoiServiceTDO>> GetDichVuKham()
        {
            return Success(new IHanoiCatalog(param).Services);
        }

        public IHanoiResultTDO<List<IHanoiRoomDetailTDO>> GetPhongKham(IHanoiPhongKhamRequestTDO data)
        {
            if (data == null || data.ServiceID <= 0)
            {
                return Error<List<IHanoiRoomDetailTDO>>("Thiếu ServiceID");
            }
            IHanoiCatalog catalog = new IHanoiCatalog(param);
            if (!catalog.Services.Exists(o => o.ServiceID == data.ServiceID))
            {
                return Error<List<IHanoiRoomDetailTDO>>("Dịch vụ không nhận đặt lịch online");
            }
            List<IHanoiRoomDetailTDO> rooms = catalog.ServiceRooms
                .Where(o => o.SERVICE_ID == data.ServiceID)
                .Select(o => catalog.GetRoom(o.ROOM_ID))
                .Select(o => new IHanoiRoomDetailTDO { RoomID = o.ID, RoomName = o.ROOM_NAME })
                .ToList();
            return Success(rooms);
        }

        public IHanoiResultTDO<List<IHanoiNgayNghiTDO>> GetNgayNghi(IHanoiNgayNghiRequestTDO data)
        {
            if (data == null || data.RoomID <= 0)
            {
                return Error<List<IHanoiNgayNghiTDO>>("Thiếu RoomID");
            }
            IHanoiCatalog catalog = new IHanoiCatalog(param);
            if (catalog.GetRoom(data.RoomID) == null)
            {
                return Error<List<IHanoiNgayNghiTDO>>("Phòng không nhận đặt lịch online");
            }
            if (data.ServiceID.HasValue && data.ServiceID.Value > 0 && !catalog.IsMapped(data.ServiceID.Value, data.RoomID))
            {
                return Error<List<IHanoiNgayNghiTDO>>("Phòng không thực hiện dịch vụ đã chọn");
            }
            return Success(catalog.GetNgayNghi(data.RoomID));
        }

        public IHanoiResultTDO<List<IHanoiGioKhamTDO>> GetGioKham(IHanoiGioKhamRequestTDO data)
        {
            if (data == null || data.ServiceID <= 0 || data.RoomID <= 0 || String.IsNullOrWhiteSpace(data.NgayKham))
            {
                return Error<List<IHanoiGioKhamTDO>>("Thiếu ServiceID, RoomID hoặc NgayKham");
            }
            DateTime date;
            if (!DateTime.TryParseExact(data.NgayKham.Trim(), "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return Error<List<IHanoiGioKhamTDO>>("NgayKham không đúng định dạng yyyyMMdd");
            }
            IHanoiCatalog catalog = new IHanoiCatalog(param);
            if (catalog.GetRoom(data.RoomID) == null)
            {
                return Error<List<IHanoiGioKhamTDO>>("Phòng không nhận đặt lịch online");
            }
            if (!catalog.IsMapped(data.ServiceID, data.RoomID))
            {
                return Error<List<IHanoiGioKhamTDO>>("Phòng không thực hiện dịch vụ đã chọn");
            }

            //Ngay nghi: GetSlots tra rong
            List<IHanoiGioKhamTDO> result = catalog.GetSlots(data.RoomID, date)
                .Select(o => new IHanoiGioKhamTDO
                {
                    STTKham = o.Block.NUM_ORDER,
                    ThoiGianKham = IHanoiCatalog.ToHourMinute(o.FromTime),
                    IsBusy = o.IsBusy
                })
                .ToList();
            return Success(result);
        }

        public IHanoiDatLichHenResultTDO DatLichHen(IHanoiDatLichHenRequestTDO data)
        {
            return new IHanoiBooking(param).DatLichHen(data);
        }

        public IHanoiResultTDO<object> HuyLichHen(IHanoiHuyLichHenRequestTDO data)
        {
            if (data == null || data.SoHenKham <= 0 || String.IsNullOrWhiteSpace(data.CCCD))
            {
                return Error<object>("Thiếu SoHenKham hoặc CCCD");
            }
            HIS_APPOINTMENT appointment = new HisAppointmentGet(param).GetById(data.SoHenKham);
            if (appointment == null || !String.Equals((appointment.CCCD_NUMBER ?? "").Trim(), data.CCCD.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return Error<object>("Không tìm thấy lịch hẹn theo SoHenKham và CCCD");
            }
            if (appointment.STATUS != HisAppointmentCFG.HIS_APPOINTMENT_STT_REQUEST)
            {
                return Error<object>(appointment.STATUS == HisAppointmentCFG.HIS_APPOINTMENT_STT_CANCLE
                    ? "Lịch hẹn đã hủy trước đó" : "Lịch hẹn đã được tiếp đón, không hủy được");
            }

            //Dieu kien STATUS = 0 trong cau UPDATE chan truong hop vua duoc duyet cung luc
            string sql = "UPDATE HIS_APPOINTMENT SET STATUS = :param0, CANCEL_REASON = :param1 WHERE ID = :param2 AND STATUS = :param3";
            if (!DAOWorker.SqlDAO.Execute(sql, HisAppointmentCFG.HIS_APPOINTMENT_STT_CANCLE, data.LyDoHuy, appointment.ID, HisAppointmentCFG.HIS_APPOINTMENT_STT_REQUEST))
            {
                throw new Exception("IHanoi: huy lich hen that bai. ID = " + appointment.ID);
            }
            //Tra so: loi chi ghi log, lich van da huy
            if (appointment.NUM_ORDER_ISSUE_ID.HasValue)
            {
                new HisNumOrderIssueHoldUtil(param).ReleaseIssueOfAppointment(appointment.NUM_ORDER_ISSUE_ID.Value);
            }
            IHanoiResultTDO<object> result = Success<object>(null);
            result.ResultMessage = "Hủy lịch khám thành công";
            return result;
        }

        public IHanoiResultTDO<List<IHanoiRoomQueueTDO>> GetSTTDangKham()
        {
            IHanoiCatalog catalog = new IHanoiCatalog(param);
            List<IHanoiRoomQueueTDO> result = catalog.Rooms
                .Select(o => new IHanoiRoomQueueTDO { RoomID = o.ID, RoomName = o.ROOM_NAME, CurrentCallingSTT = 0 })
                .ToList();
            if (result.Count == 0)
            {
                return Success(result);
            }

            //So dang kham = so lon nhat da bat dau kham hom nay cua tung phong
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            string sql = "SELECT EXECUTE_ROOM_ID, MAX(NUM_ORDER) AS NUM_ORDER FROM HIS_SERVICE_REQ"
                + " WHERE SERVICE_REQ_TYPE_ID = :" + SqlBind.AddP(sqlParams, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH)
                + " AND (IS_DELETE IS NULL OR IS_DELETE = 0)"
                + " AND INTRUCTION_DATE = :" + SqlBind.AddP(sqlParams, IHanoiCatalog.ToDateNumber(DateTime.Today))
                + " AND START_TIME IS NOT NULL AND NUM_ORDER IS NOT NULL"
                + " AND " + SqlBind.AddIn(sqlParams, "EXECUTE_ROOM_ID", result.Select(o => o.RoomID).ToList())
                + " GROUP BY EXECUTE_ROOM_ID";
            List<IHanoiRoomNumOrderRaw> rows = DAOWorker.SqlDAO.GetSql<IHanoiRoomNumOrderRaw>(sql, sqlParams);
            if (rows == null)
            {
                throw new Exception("IHanoi: khong lay duoc so dang kham");
            }
            foreach (IHanoiRoomQueueTDO item in result)
            {
                IHanoiRoomNumOrderRaw row = rows.FirstOrDefault(o => o.EXECUTE_ROOM_ID == item.RoomID);
                item.CurrentCallingSTT = row != null ? row.NUM_ORDER : 0;
            }
            return Success(result);
        }

        private static IHanoiResultTDO<T> Success<T>(T data)
        {
            return new IHanoiResultTDO<T> { Data = data, ResultCode = IHanoiResultCode.SUCCESS };
        }

        private static IHanoiResultTDO<T> Error<T>(string message)
        {
            return new IHanoiResultTDO<T> { ResultMessage = message };
        }

        public IHanoiPingTDO Ping()
        {
            IHanoiPingTDO result = new IHanoiPingTDO();
            result.TenBenhVien = HisIHanoiCFG.HOSPITAL_NAME;
            result.serverTime = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:sszzz");
            try
            {
                bool connected = DAOWorker.SqlDAO.GetSqlSingle<decimal>(SQL_PING) == 1;
                result.status = connected ? 0 : 1;
                result.message = connected ? "Connected" : "Database error";
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result.status = 1;
                result.message = "Database error";
            }
            return result;
        }
    }
}
