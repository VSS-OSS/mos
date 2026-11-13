using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.Filter;
using MOS.MANAGER.HisHolidayPolicies;
using MOS.MANAGER.HisNumOrderBlock;
using MOS.MANAGER.HisServiceSpeciality;
using MOS.MANAGER.HisSpeciality;
using MOS.SDO;
using MOS.ServicePaty;
using MOS.TDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.IHanoi
{
    /// <summary>Mot so thu tu cua phong trong ngay.</summary>
    class IHanoiSlot
    {
        //Chu luot giu cho / dat lich cua kenh iHanoi
        internal const string HOLD_OWNER = "IHANOI";

        internal HisNumOrderBlockSDO Block { get; set; }
        //HHmmss
        internal long FromTime { get; set; }
        internal bool IsBusy { get; set; }
    }

    /// <summary>
    /// Danh muc mo cho iHanoi dat lich (vCong 62017).
    /// - Phong: phong kham (IS_EXAM) dang hoat dong, tich "Cho phep dat lich online", cap so theo block
    ///   (IS_BLOCK_NUM_ORDER, can cho GetGioKham) va co lich lam viec HIS_ROOM_TIME.
    /// - Dich vu: dich vu kham la, dang hoat dong, gan voi phong tren qua HIS_SERVICE_ROOM, co gia > 0.
    /// - Ngay nghi: ngay trong tuan phong khong co HIS_ROOM_TIME + HIS_HOLIDAY_POLICIES ap cho moi doi tuong
    ///   va phu het gio lam viec cua phong trong ngay.
    /// </summary>
    class IHanoiCatalog : BusinessBase
    {
        private const string HOLIDAY_DEFAULT_REASON = "Bệnh viện nghỉ";
        private const long END_OF_DAY = 235959;

        private List<V_HIS_ROOM> rooms;
        private Dictionary<long, List<V_HIS_ROOM_TIME>> roomTimes;
        private List<IHanoiServiceTDO> services;
        private List<V_HIS_SERVICE_ROOM> serviceRooms;
        private List<HIS_HOLIDAY_POLICIES> holidayPolicies;

        internal IHanoiCatalog(CommonParam param)
            : base(param)
        {
            this.LoadRooms();
            this.LoadServices();
        }

        /// <summary>Phong mo dat lich online.</summary>
        internal List<V_HIS_ROOM> Rooms
        {
            get { return this.rooms; }
        }

        /// <summary>Dich vu kham mo dat lich online (da co gia).</summary>
        internal List<IHanoiServiceTDO> Services
        {
            get { return this.services; }
        }

        /// <summary>Anh xa dich vu - phong, chi gom dich vu va phong o tren.</summary>
        internal List<V_HIS_SERVICE_ROOM> ServiceRooms
        {
            get { return this.serviceRooms; }
        }

        internal V_HIS_ROOM GetRoom(long roomId)
        {
            return this.rooms.FirstOrDefault(o => o.ID == roomId);
        }

        internal bool IsMapped(long serviceId, long roomId)
        {
            return this.serviceRooms.Exists(o => o.SERVICE_ID == serviceId && o.ROOM_ID == roomId);
        }

        internal IHanoiRoomTDO ToRoomTDO(V_HIS_ROOM room)
        {
            List<V_HIS_ROOM_TIME> times = this.roomTimes[room.ID];
            IHanoiRoomTDO result = new IHanoiRoomTDO();
            result.RoomID = room.ID;
            result.RoomName = room.ROOM_NAME;
            result.ViTri = room.ADDRESS;
            result.GioBatDau = ToHourMinute(times.Min(o => ToTimeNumber(o.FROM_TIME).Value));
            result.GioKetThuc = ToHourMinute(times.Max(o => ToTimeNumber(o.TO_TIME).Value));
            return result;
        }

        /// <summary>Cac ngay phong khong nhan lich tu hom nay den het so ngay duoc dat truoc.</summary>
        internal List<IHanoiNgayNghiTDO> GetNgayNghi(long roomId)
        {
            List<IHanoiNgayNghiTDO> result = new List<IHanoiNgayNghiTDO>();
            DateTime today = DateTime.Today;
            for (int i = 0; i <= HisIHanoiCFG.MAX_BOOKING_DAYS; i++)
            {
                DateTime date = today.AddDays(i);
                string reason = this.GetClosedReason(roomId, date);
                if (reason != null)
                {
                    result.Add(new IHanoiNgayNghiTDO { NgayNghi = date.ToString("yyyyMMdd"), LyDo = reason });
                }
            }
            return result;
        }

        /// <summary>Ly do phong nghi trong ngay; null = phong lam viec. Dung lai khi dat lich (Buoc 6).</summary>
        internal string GetClosedReason(long roomId, DateTime date)
        {
            //HIS_ROOM_TIME.DAY va HIS_HOLIDAY_POLICIES.DAY_OF_WEEK: 1 = Chu nhat ... 7 = Thu 7
            int dayOfWeek = (int)date.DayOfWeek + 1;
            List<V_HIS_ROOM_TIME> times;
            List<V_HIS_ROOM_TIME> dayTimes = this.roomTimes.TryGetValue(roomId, out times)
                ? times.Where(o => o.DAY == dayOfWeek).ToList() : null;
            if (dayTimes == null || dayTimes.Count == 0)
            {
                return DayOfWeekName(date.DayOfWeek) + " phòng không khám";
            }

            long start = dayTimes.Min(o => ToTimeNumber(o.FROM_TIME).Value);
            long end = dayTimes.Max(o => ToTimeNumber(o.TO_TIME).Value);
            //Chi nghi theo gio (khong phu het gio lam viec) thi van la ngay lam viec, GetGioKham se danh dau ban
            HIS_HOLIDAY_POLICIES policy = this.GetHolidayPolicies(date)
                .FirstOrDefault(o => (o.TIME_FROM ?? 0) <= start && (o.TIME_TO ?? END_OF_DAY) >= end);
            if (policy != null)
            {
                return String.IsNullOrWhiteSpace(policy.HOLIDAY_POLICIES_NAME) ? HOLIDAY_DEFAULT_REASON : policy.HOLIDAY_POLICIES_NAME;
            }
            return null;
        }

        /// <summary>Ban ghi ngay nghi ap dung cho ngay (ca nghi ca ngay va nghi theo gio).</summary>
        internal List<HIS_HOLIDAY_POLICIES> GetHolidayPolicies(DateTime date)
        {
            if (this.holidayPolicies == null)
            {
                HisHolidayPoliciesFilterQuery filter = new HisHolidayPoliciesFilterQuery();
                filter.IS_ACTIVE = Constant.IS_TRUE;
                List<HIS_HOLIDAY_POLICIES> all = new HisHolidayPoliciesGet(param).Get(filter);
                //Ban ghi gan doi tuong benh nhan chi ap khi biet loai kham, khong dung cho lich chung
                this.holidayPolicies = all != null
                    ? all.Where(o => !o.PATIENT_TYPE_ID.HasValue).ToList()
                    : new List<HIS_HOLIDAY_POLICIES>();
            }
            return this.holidayPolicies.Where(o => IsHolidayOf(o, date)).ToList();
        }

        /// <summary>
        /// Cac so cua phong trong ngay kem trang thai ban (dung chung cho GetGioKham va DatLichHen).
        /// Ban = da cap, dang co nguoi giu, hoac nam trong khung nghi theo gio. Ngay nghi: tra rong.
        /// </summary>
        internal List<IHanoiSlot> GetSlots(long roomId, DateTime date)
        {
            List<IHanoiSlot> result = new List<IHanoiSlot>();
            if (this.GetClosedReason(roomId, date) != null)
            {
                return result;
            }

            HisNumOrderBlockOccupiedStatusFilter filter = new HisNumOrderBlockOccupiedStatusFilter();
            filter.ROOM_ID = roomId;
            filter.ISSUE_DATE = ToDateNumber(date);
            filter.HOLD_OWNER = IHanoiSlot.HOLD_OWNER;
            List<HisNumOrderBlockSDO> blocks = new HisNumOrderBlockGet(param).GetOccupiedStatus(filter);
            if (blocks == null)
            {
                throw new Exception("IHanoi: khong lay duoc trang thai so cua phong " + roomId + " ngay " + date.ToString("yyyyMMdd"));
            }

            List<HIS_HOLIDAY_POLICIES> policies = this.GetHolidayPolicies(date);
            foreach (HisNumOrderBlockSDO block in blocks.OrderBy(o => o.NUM_ORDER))
            {
                long? from = ToTimeNumber(block.FROM_TIME);
                long? to = ToTimeNumber(block.TO_TIME);
                if (!from.HasValue || !to.HasValue) continue;

                bool inHoliday = policies.Exists(o => from.Value < (o.TIME_TO ?? END_OF_DAY) && to.Value > (o.TIME_FROM ?? 0));
                IHanoiSlot slot = new IHanoiSlot();
                slot.Block = block;
                slot.FromTime = from.Value;
                slot.IsBusy = block.IS_ISSUED == Constant.IS_TRUE || block.IS_HOLDING == Constant.IS_TRUE || inHoliday;
                result.Add(slot);
            }
            return result;
        }

        /// <summary>Dau ngay dang yyyyMMdd000000.</summary>
        internal static long ToDateNumber(DateTime date)
        {
            return Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(date.Date).Value;
        }

        private void LoadRooms()
        {
            this.roomTimes = (HisRoomTimeCFG.DATA ?? new List<V_HIS_ROOM_TIME>())
                .Where(o => o.IS_ACTIVE == Constant.IS_TRUE && ToTimeNumber(o.FROM_TIME).HasValue && ToTimeNumber(o.TO_TIME).HasValue)
                .GroupBy(o => o.ROOM_ID)
                .ToDictionary(g => g.Key, g => g.ToList());

            this.rooms = (HisRoomCFG.DATA ?? new List<V_HIS_ROOM>())
                .Where(o => o.IS_ACTIVE == Constant.IS_TRUE
                    && o.ROOM_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__XL
                    && o.IS_EXAM == Constant.IS_TRUE
                    && o.IS_ALLOW_ONLINE_BOOKING == Constant.IS_TRUE
                    && o.IS_BLOCK_NUM_ORDER == Constant.IS_TRUE
                    && this.roomTimes.ContainsKey(o.ID))
                .OrderBy(o => o.ID)
                .ToList();
        }

        private void LoadServices()
        {
            Dictionary<long, V_HIS_ROOM> roomById = this.rooms.ToDictionary(o => o.ID);
            Dictionary<long, V_HIS_SERVICE> serviceById = (HisServiceCFG.DATA_VIEW ?? new List<V_HIS_SERVICE>())
                .Where(o => o.SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__KH
                    && o.IS_ACTIVE == Constant.IS_TRUE
                    && o.IS_LEAF == Constant.IS_TRUE)
                .ToDictionary(o => o.ID);

            List<V_HIS_SERVICE_ROOM> mappings = (HisServiceRoomCFG.DATA_VIEW ?? new List<V_HIS_SERVICE_ROOM>())
                .Where(o => o.IS_ACTIVE == Constant.IS_TRUE && roomById.ContainsKey(o.ROOM_ID) && serviceById.ContainsKey(o.SERVICE_ID))
                .OrderBy(o => o.SERVICE_ID).ThenBy(o => o.ROOM_ID)
                .ToList();

            Dictionary<long, string> specialityNames = this.GetSpecialityNames();
            Dictionary<long, long> serviceSpecialities = this.GetServiceSpecialities(mappings.Select(o => o.SERVICE_ID).Distinct().ToList());

            //Gia tham chieu luc 09:00 hom nay (gio hanh chinh) de khong lech theo luc Gateway goi
            long priceTime = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Today.AddHours(9)).Value;

            this.services = new List<IHanoiServiceTDO>();
            foreach (IGrouping<long, V_HIS_SERVICE_ROOM> group in mappings.GroupBy(o => o.SERVICE_ID))
            {
                V_HIS_SERVICE service = serviceById[group.Key];
                //Gia va chuyen khoa lay theo phong dau tien thuc hien dich vu
                V_HIS_ROOM room = roomById[group.First().ROOM_ID];

                IHanoiServiceTDO tdo = new IHanoiServiceTDO();
                tdo.ServiceID = service.ID;
                tdo.ServiceName = service.SERVICE_NAME;
                tdo.GiaDichVu = GetPrice(room, service.ID, HisPatientTypeCFG.PATIENT_TYPE_ID__HOSPITAL_FEE, priceTime);
                tdo.GiaBHYT = GetPrice(room, service.ID, HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT, priceTime);
                if ((tdo.GiaDichVu ?? 0) <= 0 && (tdo.GiaBHYT ?? 0) <= 0)
                {
                    continue;
                }

                string specialityName = null;
                long specialityId;
                if (serviceSpecialities.TryGetValue(service.ID, out specialityId))
                {
                    specialityNames.TryGetValue(specialityId, out specialityName);
                }
                if (specialityName == null && room.SPECIALITY_ID.HasValue)
                {
                    specialityNames.TryGetValue(room.SPECIALITY_ID.Value, out specialityName);
                }
                tdo.ChuyenKhoa = specialityName ?? room.DEPARTMENT_NAME;
                this.services.Add(tdo);
            }

            HashSet<long> serviceIds = new HashSet<long>(this.services.Select(o => o.ServiceID));
            this.serviceRooms = mappings.Where(o => serviceIds.Contains(o.SERVICE_ID)).ToList();
        }

        private Dictionary<long, string> GetSpecialityNames()
        {
            HisSpecialityFilterQuery filter = new HisSpecialityFilterQuery();
            filter.IS_ACTIVE = Constant.IS_TRUE;
            List<HIS_SPECIALITY> data = new HisSpecialityGet(param).Get(filter);
            return data != null
                ? data.Where(o => !String.IsNullOrWhiteSpace(o.SPECIALITY_NAME)).ToDictionary(o => o.ID, o => o.SPECIALITY_NAME)
                : new Dictionary<long, string>();
        }

        /// <summary>Dich vu -> chuyen khoa (dich vu gan nhieu chuyen khoa thi lay ban ghi ID nho nhat).</summary>
        private Dictionary<long, long> GetServiceSpecialities(List<long> serviceIds)
        {
            Dictionary<long, long> result = new Dictionary<long, long>();
            if (serviceIds.Count == 0) return result;

            HisServiceSpecialityFilterQuery filter = new HisServiceSpecialityFilterQuery();
            filter.IS_ACTIVE = Constant.IS_TRUE;
            filter.SERVICE_IDs = serviceIds;
            List<HIS_SERVICE_SPECIALITY> data = new HisServiceSpecialityGet(param).Get(filter);
            if (data != null)
            {
                foreach (HIS_SERVICE_SPECIALITY item in data.OrderBy(o => o.ID))
                {
                    if (!result.ContainsKey(item.SERVICE_ID))
                    {
                        result[item.SERVICE_ID] = item.SPECIALITY_ID;
                    }
                }
            }
            return result;
        }

        private static decimal? GetPrice(V_HIS_ROOM room, long serviceId, long patientTypeId, long priceTime)
        {
            V_HIS_SERVICE_PATY paty = ServicePatyUtil.GetApplied(HisServicePatyCFG.DATA, room.BRANCH_ID, room.ID, null, null, priceTime, priceTime, serviceId, patientTypeId, null);
            if (paty == null) return null;
            //Bo cac so 0 thua sau dau phay (vd 42100.0000 -> 42100)
            return paty.PRICE * (1 + paty.VAT_RATIO) / 1.000000000000000000000000000000000m;
        }

        private static bool IsHolidayOf(HIS_HOLIDAY_POLICIES policy, DateTime date)
        {
            //Ban ghi cu chua co HOLIDAY_POLICIES_TYPE: suy ra theo truong co gia tri (giong FE DepositService)
            short type = policy.HOLIDAY_POLICIES_TYPE
                ?? (short)(policy.DAY_OF_WEEK.HasValue ? 1 : (policy.DAY_OF_YEAR.HasValue ? 2 : 3));
            switch (type)
            {
                case 1:
                    return policy.DAY_OF_WEEK == (int)date.DayOfWeek + 1;
                case 2:
                    //MMdd
                    return policy.DAY_OF_YEAR == date.Month * 100 + date.Day;
                case 3:
                    //yyyyMMdd
                    return policy.HOLIDAY == date.Year * 10000 + date.Month * 100 + date.Day;
                default:
                    return false;
            }
        }

        /// <summary>"0700", "070000" -> 70000 (HHmmss).</summary>
        internal static long? ToTimeNumber(string value)
        {
            long number;
            if (String.IsNullOrWhiteSpace(value) || !long.TryParse(value.Trim(), out number)) return null;
            return value.Trim().Length <= 4 ? number * 100 : number;
        }

        internal static string ToHourMinute(long timeNumber)
        {
            return String.Format("{0:00}:{1:00}", timeNumber / 10000, timeNumber / 100 % 100);
        }

        private static string DayOfWeekName(DayOfWeek day)
        {
            return day == DayOfWeek.Sunday ? "Chủ nhật" : "Thứ " + ((int)day + 1);
        }
    }
}
