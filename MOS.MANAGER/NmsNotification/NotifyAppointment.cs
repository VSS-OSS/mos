using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTreatment.AppointmentZaloReminder;
using MOS.MANAGER.HisBranch;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.MANAGER.HisService;
using MOS.MANAGER.HpsNotification;
using MOS.MANAGER.ZaloGateway;
using MOS.Integration.ZaloSms;

namespace MOS.MANAGER.NmsNotification
{
    public class NotifyAppointment : BusinessBase
    {
        //vCong 62522: nhanh Zalo cu (ZALO_MODE = 1) goi API OneSMS (CONEK) bang tai khoan CONEK_USERNAME
        private static readonly IntegrationPartner ZALO_PARTNER = IntegrationPartner.Messaging("Zalo ZNS qua OneSMS (CONEK)");

        public NotifyAppointment()
            : base()
        {

        }
        public NotifyAppointment(Inventec.Core.CommonParam param)
            : base(param)
        {

        }

        public bool Run()
        {
            bool result = false;
            try
            {
                // PA2: when APPOINTMENT_ZALO_SCHEDULE is configured, run multi-slot scheduler (fired every 5 min by Quartz)
                // and skip the legacy single-pass branches below to avoid duplicate sends.
                if (TryProcessZaloSchedule())
                {
                    return true;
                }

                //khởi tạo một thread để thực hiện push thông báo cho bệnh nhân.
                if (HisServiceReqCFG.AUTO_MOS_BENHNHAN_NOTIFY_OPTION
                        && HisServiceReqCFG.AUTO_MOS_BENH_NHAN_NOTIFY_APPOINTMENT_DATE_BEFORE > 0)
                {
                    var appointmentDate = DateTime.Today.AddDays(HisServiceReqCFG.AUTO_MOS_BENH_NHAN_NOTIFY_APPOINTMENT_DATE_BEFORE ?? 1);
                    this.IntegrateThreadInit(appointmentDate);
                }

                if (TheVietCFG.DATE_BEFORE_NOTIFY_APPOINTMENT.Value > 0)
                {
                    var appointmentDate = DateTime.Today.AddDays(TheVietCFG.DATE_BEFORE_NOTIFY_APPOINTMENT ?? 1);
                    List<V_HIS_TREATMENT> treatments = GetValidTreatments(appointmentDate);
                    if (IsNotNullOrEmpty(treatments))
                    {
                        foreach (var item in treatments)
                        {
                            List<string> phoneNumbers = new List<string>();
                            if (!String.IsNullOrWhiteSpace(item.TDL_PATIENT_MOBILE)) phoneNumbers.Add(item.TDL_PATIENT_MOBILE);
                            if (!String.IsNullOrWhiteSpace(item.TDL_PATIENT_PHONE)) phoneNumbers.Add(item.TDL_PATIENT_PHONE);
                            if (!String.IsNullOrWhiteSpace(item.TDL_PATIENT_RELATIVE_MOBILE)) phoneNumbers.Add(item.TDL_PATIENT_RELATIVE_MOBILE);
                            if (!String.IsNullOrWhiteSpace(item.TDL_PATIENT_RELATIVE_PHONE)) phoneNumbers.Add(item.TDL_PATIENT_RELATIVE_PHONE);
                            foreach (var phoneNumber in phoneNumbers)
                            {
                                HIS_BRANCH branch = HisBranchCFG.DATA.Where(o => o.ID == item.BRANCH_ID).FirstOrDefault();
                                V_HIS_SERVICE service = item.APPOINTMENT_EXAM_SERVICE_ID.HasValue ? HisServiceCFG.DATA_VIEW.Where(o => o.ID == item.APPOINTMENT_EXAM_SERVICE_ID).FirstOrDefault() : null;
                                string content = String.Format(MOS.MANAGER.Base.MessageUtil.GetMessage(MOS.LibraryMessage.Message.Enum.AppointmentSchedule_BanCoLichHenTaiKhamVuiLongSapXepThoiGianDeCoMatDungNgay, param.LanguageCode)
                                                                                                        , service != null ? service.SERVICE_NAME : ""
                                                                                                        , Inventec.Common.DateTime.Convert.SystemDateTimeToDateString(appointmentDate)
                                                                                                        , branch != null ? branch.BRANCH_NAME : "");
                                var category = NmsNotificationSend.Category.TAI_KHAM;
                                bool resultNmsNotification = new NmsNotificationSend(new CommonParam()).SendByIdentifierInfo(content, "", phoneNumber, category);
                                if (resultNmsNotification)
                                {
                                    Inventec.Common.Logging.LogSystem.Info(String.Format("Thanh cong gui thong bao den SDT:{0}.", phoneNumber));
                                    break;
                                }
                            }
                        }
                        result = true;
                    }
                    else
                    {
                        Inventec.Common.Logging.LogSystem.Info("__NotifyAppointment.Run() : Khong tim thay ho so dieu tri nao can thong bao lich tai kham!");
                    }
                }

                //Gui thong bao nhac lich hen kham qua Zalo ZNS
                this.ProcessZaloAppointmentNotify();

            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private List<V_HIS_TREATMENT> GetValidTreatments(DateTime appointmentDate)
        {
            HisTreatmentViewFilterQuery filterTreatment = new HisTreatmentViewFilterQuery();
            filterTreatment.HAS_MOBILE = true;
            filterTreatment.IS_PAUSE = true;
            filterTreatment.APPOINTMENT_DATE = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(appointmentDate);
            List<V_HIS_TREATMENT> treatments = new HisTreatmentGet().GetView(filterTreatment);
            if (!IsNotNullOrEmpty(treatments)) return treatments;

            filterTreatment = new HisTreatmentViewFilterQuery();
            filterTreatment.PATIENT_IDs = treatments.Select(o => o.PATIENT_ID).ToList();
            filterTreatment.IN_DATE_TO = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Today.AddDays(-1)).Value;
            List<V_HIS_TREATMENT> treatments_ToCheck = new HisTreatmentGet().GetView(filterTreatment);
            List<long> duplicateTreatmentIDs = new List<long>();
            var today = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Today).Value;
            var groups = treatments_ToCheck.GroupBy(o => o.PATIENT_ID).ToList();
            foreach (var group in groups)
            {
                var treatmentsCheck = treatments.Where(o => o.PATIENT_ID == group.Key).ToList();
                var lastInTreatment = treatmentsCheck.OrderByDescending(o => o.IN_DATE).FirstOrDefault();
                if (IsNotNullOrEmpty(group.Where(o => o.IN_DATE > lastInTreatment.IN_DATE).ToList()))
                    duplicateTreatmentIDs.AddRange(treatmentsCheck.Select(o => o.ID));
            }
            return treatments.Where(o => !duplicateTreatmentIDs.Contains(o.ID)).ToList();
        }

        /// <summary>
        /// PA2 multi-slot: lấy hồ sơ có lịch tái khám trong NGÀY mục tiêu.
        /// Lịch hẹn được lưu ở APPOINTMENT_TIME (APPOINTMENT_DATE thực tế luôn null), nên lọc theo
        /// APPOINTMENT_TIME trong khoảng [00:00:00, 23:59:59] của ngày + có SĐT. Không lọc IS_PAUSE (theo spec).
        /// </summary>
        private List<HIS_TREATMENT> GetTreatmentsForZaloSchedule(DateTime day)
        {
            // Dùng filter non-view có sẵn APPOINTMENT_TIME_FROM/TO + HAS_MOBILE (không thêm gì vào filter dùng chung).
            HisTreatmentFilterQuery filter = new HisTreatmentFilterQuery();
            filter.HAS_MOBILE = true;
            filter.APPOINTMENT_TIME_FROM = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(day.Date);
            filter.APPOINTMENT_TIME_TO = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(day.Date.AddDays(1).AddSeconds(-1));
            return new HisTreatmentGet().Get(filter);
        }

        private void ProcessZaloAppointmentNotify()
        {
            try
            {
                // Legacy OneSMS path. PA2: only run when mode = OneSMS; FNS mode goes through the
                // multi-slot scheduler (see TryProcessZaloSchedule) or, when schedule is empty,
                // through the SendAppointmentZalo API (interactive only).
                if (SmsCFG.ZALO_MODE != 1
                    || string.IsNullOrWhiteSpace(SmsCFG.CONEK_USERNAME)
                    || string.IsNullOrWhiteSpace(SmsCFG.CONEK_PASSWORD))
                    return;

                string templateId = SmsCFG.GetTemplateIdsKey("APPOINTMENT_REMINDER");
                if (string.IsNullOrWhiteSpace(templateId))
                    return;

                // Truoc day thieu MOS.SMS.ZALO_TEMPLATE_PARAMS thi GetTemplateParamsKey loi null nen nhanh nay khong gui duoc.
                // GetTemplateParamsKey da an toan voi null -> chan rieng o day de vien chua khai anh xa khong tu dung gui tin that.
                if (SmsCFG.ZALO_TEMPLATE_PARAMS == null || SmsCFG.ZALO_TEMPLATE_PARAMS.Count == 0)
                {
                    Inventec.Common.Logging.LogSystem.Warn("__ProcessZaloAppointmentNotify: chua khai MOS.SMS.ZALO_TEMPLATE_PARAMS -> bo qua, khong gui Zalo nhac tai kham.");
                    return;
                }

                int dateBefore = TheVietCFG.DATE_BEFORE_NOTIFY_APPOINTMENT ?? 1;
                if (HisServiceReqCFG.AUTO_MOS_BENH_NHAN_NOTIFY_APPOINTMENT_DATE_BEFORE.HasValue
                    && HisServiceReqCFG.AUTO_MOS_BENH_NHAN_NOTIFY_APPOINTMENT_DATE_BEFORE.Value > 0)
                {
                    dateBefore = HisServiceReqCFG.AUTO_MOS_BENH_NHAN_NOTIFY_APPOINTMENT_DATE_BEFORE.Value;
                }
                if (dateBefore <= 0) return;

                var appointmentDate = DateTime.Today.AddDays(dateBefore);
                List<V_HIS_TREATMENT> treatments = GetValidTreatments(appointmentDate);
                if (!IsNotNullOrEmpty(treatments))
                {
                    Inventec.Common.Logging.LogSystem.Info("__ProcessZaloAppointmentNotify: Khong tim thay ho so dieu tri nao can thong bao lich tai kham qua Zalo!");
                    return;
                }

                foreach (var item in treatments)
                {
                    List<string> phoneNumbers = new List<string>();
                    if (!String.IsNullOrWhiteSpace(item.TDL_PATIENT_MOBILE)) phoneNumbers.Add(item.TDL_PATIENT_MOBILE);
                    if (!String.IsNullOrWhiteSpace(item.TDL_PATIENT_PHONE)) phoneNumbers.Add(item.TDL_PATIENT_PHONE);
                    if (!String.IsNullOrWhiteSpace(item.TDL_PATIENT_RELATIVE_MOBILE)) phoneNumbers.Add(item.TDL_PATIENT_RELATIVE_MOBILE);
                    if (!String.IsNullOrWhiteSpace(item.TDL_PATIENT_RELATIVE_PHONE)) phoneNumbers.Add(item.TDL_PATIENT_RELATIVE_PHONE);

                    if (phoneNumbers.Count == 0) continue;
                    phoneNumbers = phoneNumbers.Distinct().ToList();

                    string patientName = item.TDL_PATIENT_NAME ?? "";
                    string patientCode = item.TDL_PATIENT_CODE ?? "";
                    string reExamDate = Inventec.Common.DateTime.Convert.SystemDateTimeToDateString(appointmentDate) ?? "";

                    // Lấy khoa khám từ APPOINTMENT_EXAM_ROOM_IDS → V_HIS_ROOM → DEPARTMENT_NAME
                    string departmentName = "";
                    if (!string.IsNullOrWhiteSpace(item.APPOINTMENT_EXAM_ROOM_IDS))
                    {
                        var roomIds = item.APPOINTMENT_EXAM_ROOM_IDS.Split(',')
                            .Where(s => !string.IsNullOrWhiteSpace(s))
                            .Select(s => { long id; return long.TryParse(s.Trim(), out id) ? id : 0; })
                            .Where(id => id > 0)
                            .ToList();
                        if (roomIds.Count > 0 && HisRoomCFG.DATA != null)
                        {
                            departmentName = string.Join(",", HisRoomCFG.DATA
                                .Where(r => roomIds.Contains(r.ID) && !string.IsNullOrWhiteSpace(r.DEPARTMENT_NAME))
                                .Select(r => r.DEPARTMENT_NAME)
                                .Distinct());
                        }
                    }

                    foreach (var phoneNumber in phoneNumbers)
                    {
                        bool sent = TrySendZaloAppointmentNotification(templateId, phoneNumber, patientName, patientCode, reExamDate, departmentName);
                        if (sent)
                        {
                            Inventec.Common.Logging.LogSystem.Info(String.Format("Zalo appointment notify thanh cong. SDT:{0}, BN:{1}", phoneNumber, patientCode));
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private bool TrySendZaloAppointmentNotification(string templateId, string phoneNumber,
            string patientName, string patientCode, string reExamDate, string departmentName)
        {
            try
            {
                ZaloSmsOptions options = new ZaloSmsOptions();
                if (!string.IsNullOrWhiteSpace(SmsCFG.ZALO_API_BASE_URL))
                    options.BaseUrl = SmsCFG.ZALO_API_BASE_URL;
                options.Username = SmsCFG.CONEK_USERNAME;
                options.Password = SmsCFG.CONEK_PASSWORD;
                options.BrandName = SmsCFG.ZALO_BRANDNAME;
                options.BrandNameSms = SmsCFG.ZALO_BRANDNAME_SMS;
                options.EnableResendSms = false;

                IZaloLogger logger = new ZaloLogger();
                IPhoneValidator phoneValidator = new PhoneValidator();
                IResponseHandler responseHandler = new ResponseHandler();

                using (IZaloApiClient apiClient = new ZaloApiClient(options, logger))
                {
                    IZaloSmsService zaloService = new ZaloSmsService(apiClient, phoneValidator, responseHandler, logger, options);

                    SendMessageRequest request = new SendMessageRequest();
                    request.PhoneNumber = phoneNumber;
                    request.TemplateId = templateId;
                    request.UseUnicode = true;
                    request.MessageType = MessageType.Zns;

                    request.TemplateData = new Dictionary<string, string>();
                    request.TemplateData[SmsCFG.GetTemplateParamsKey("ho_ten")] = patientName;
                    request.TemplateData[SmsCFG.GetTemplateParamsKey("ma_benh_nhan")] = patientCode;
                    request.TemplateData[SmsCFG.GetTemplateParamsKey("ngay_tai_kham")] = reExamDate;
                    request.TemplateData[SmsCFG.GetTemplateParamsKey("khoa_kham")] = departmentName;

                    SendMessageResponse response = zaloService.SendMessageAsync(request).Result;

                    if (response == null || !response.Success)
                    {
                        //vCong 62522: job nen, khong co cot ly do -> ghi log da phan loai nguon loi
                        Inventec.Common.Logging.LogSystem.Warn((response != null
                                ? IntegrationErrorMessage.TagText(ErrorSource.Partner, ZALO_PARTNER, string.Format("Gửi Zalo nhắc lịch tái khám thất bại - Mã {0}: {1}", response.ErrorCode, response.ErrorMessage))
                                : IntegrationErrorMessage.TagText(ErrorSource.Connection, ZALO_PARTNER, "Gửi Zalo nhắc lịch tái khám: không nhận được phản hồi"))
                            + " (BN: " + patientCode + ")");
                    }
                    return response != null && response.Success;
                }
            }
            catch (AggregateException agg)
            {
                Inventec.Common.Logging.LogSystem.Error(agg);
                Inventec.Common.Logging.LogSystem.Error(IntegrationErrorMessage.TagException(agg, ZALO_PARTNER) + " (gửi Zalo nhắc lịch tái khám, BN: " + patientCode + ")");
                return false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                Inventec.Common.Logging.LogSystem.Error(IntegrationErrorMessage.TagException(ex, ZALO_PARTNER) + " (gửi Zalo nhắc lịch tái khám, BN: " + patientCode + ")");
                return false;
            }
        }

        /// <summary>
        /// PA2 multi-slot scheduler. Reads APPOINTMENT_ZALO_SCHEDULE ("N;HH:mm|N;HH:mm").
        /// Returns true when the schedule is configured (so the legacy single-pass branch is skipped).
        /// Slot match window is +/- (cron interval / 2). Quartz fires this method every 5 minutes
        /// when the schedule is configured, so window = 5 minutes.
        /// </summary>
        private bool TryProcessZaloSchedule()
        {
            try
            {
                var slots = SmsCFG.APPOINTMENT_ZALO_SCHEDULE;
                if (slots == null || slots.Count == 0) return false;

                int zaloMode = ZaloGatewayProvider.Mode;
                if (!ZaloGatewayProvider.IsEnabled(zaloMode))
                {
                    // Schedule configured but Zalo turned off — treat as configured so we don't double-send via legacy.
                    Inventec.Common.Logging.LogSystem.Info("__TryProcessZaloSchedule: APPOINTMENT_ZALO_SCHEDULE configured but ZALO_MODE=" + zaloMode + ". Skip.");
                    return true;
                }

                DateTime now = DateTime.Now;
                // Cua so khop slot: nho hon 1/2 chu ky cron (5 phut) de moi slot chi khop DUNG 1 nhip cron
                // -> tranh gui trung trong cung mot slot (vi cac slot trung gian khong duoc danh dau IS_APPOINTMENT_REMINDED).
                const double slotWindowMinutes = 2.5;

                // Moc gan ngay hen nhat (DaysBefore nho nhat) = lan nhac CUOI cung -> chi lan nay moi set IS_APPOINTMENT_REMINDED = 1.
                int minDaysBefore = slots.Min(s => s.DaysBefore);

                bool anyProcessed = false;
                foreach (var slot in slots)
                {
                    DateTime slotTimeToday = new DateTime(now.Year, now.Month, now.Day, slot.Hour, slot.Minute, 0);
                    double diffMinutes = Math.Abs((now - slotTimeToday).TotalMinutes);
                    if (diffMinutes > slotWindowMinutes)
                    {
                        Inventec.Common.Logging.LogSystem.Info(string.Format("__TryProcessZaloSchedule: slot {0};{1:D2}:{2:D2} khong khop gio (now={3:HH:mm}, lech {4:0.#}p)", slot.DaysBefore, slot.Hour, slot.Minute, now, diffMinutes));
                        continue;
                    }

                    bool isLastReminder = slot.DaysBefore == minDaysBefore;
                    DateTime appointmentDate = DateTime.Today.AddDays(slot.DaysBefore);
                    List<HIS_TREATMENT> treatments = GetTreatmentsForZaloSchedule(appointmentDate);
                    int total = treatments == null ? 0 : treatments.Count;
                    Inventec.Common.Logging.LogSystem.Info(string.Format("__TryProcessZaloSchedule: slot KHOP {0};{1:D2}:{2:D2} -> ngay hen={3:dd/MM/yyyy}, tim thay {4} ho so (loc APPOINTMENT_TIME), lanCuoi={5}", slot.DaysBefore, slot.Hour, slot.Minute, appointmentDate, total, isLastReminder));
                    if (!IsNotNullOrEmpty(treatments)) continue;

                    List<long> ids = new List<long>();
                    foreach (var t in treatments)
                    {
                        // Chi bo qua khi DA hoan tat nhac (set o lan cuoi). Cac lan trung gian khong set co nen van gui tiep.
                        if (t.IS_APPOINTMENT_REMINDED.HasValue && t.IS_APPOINTMENT_REMINDED.Value == 1)
                        {
                            Inventec.Common.Logging.LogSystem.Info(string.Format("__TryProcessZaloSchedule: BO QUA (da nhac) -> treatmentCode={0}, BN={1}", t.TREATMENT_CODE, t.TDL_PATIENT_NAME));
                            continue;
                        }
                        ids.Add(t.ID);
                        string phone = !string.IsNullOrWhiteSpace(t.TDL_PATIENT_MOBILE) ? t.TDL_PATIENT_MOBILE : t.TDL_PATIENT_PHONE;
                        Inventec.Common.Logging.LogSystem.Info(string.Format("__TryProcessZaloSchedule: SE NHAC -> treatmentCode={0}, BN={1}, SDT={2}, danhDauDaNhac={3}", t.TREATMENT_CODE, t.TDL_PATIENT_NAME, phone, isLastReminder));
                    }

                    if (ids.Count > 0)
                    {
                        anyProcessed = true;
                        Inventec.Common.Logging.LogSystem.Info(string.Format("__TryProcessZaloSchedule: gui Zalo cho {0} ho so (slot {1} ngay truoc, danhDauDaNhac={2})", ids.Count, slot.DaysBefore, isLastReminder));
                        // markReminded = isLastReminder: chi danh dau IS_APPOINTMENT_REMINDED = 1 o lan nhac cuoi cung.
                        new ZaloAppointmentReminderService(param).SendForTreatmentList(ids, null, isLastReminder);
                    }
                }

                if (!anyProcessed)
                {
                    Inventec.Common.Logging.LogSystem.Info("__TryProcessZaloSchedule: no slot matches current time or no treatments to remind");
                }
                return true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return true; // do not fall through to legacy branch on error to avoid duplicate behaviour
            }
        }

        private void IntegrateThreadInit(DateTime appointmentDate)
        {
            HisTreatmentViewFilterQuery filterTreatment = new HisTreatmentViewFilterQuery();
            filterTreatment.HAS_PERSON_CODE = true;
            filterTreatment.IS_PAUSE = true;
            filterTreatment.APPOINTMENT_DATE = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(appointmentDate);
            List<V_HIS_TREATMENT> treatments = new HisTreatmentGet().GetView(filterTreatment);
            if (!IsNotNullOrEmpty(treatments)) return;

            filterTreatment = new HisTreatmentViewFilterQuery();
            filterTreatment.PATIENT_IDs = treatments.Select(o => o.PATIENT_ID).ToList();
            filterTreatment.IN_DATE_TO = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Today.AddDays(-1)).Value;
            filterTreatment.HAS_APPOINTMENT_CODE = true;

            List<V_HIS_TREATMENT> treatments_ToCheck = new HisTreatmentGet().GetView(filterTreatment);

            foreach (var item in treatments)
            {
                if (treatments_ToCheck.Any(t => t.APPOINTMENT_CODE == item.TREATMENT_CODE)) continue;
                HIS_BRANCH branch = HisBranchCFG.DATA.Where(o => o.ID == item.BRANCH_ID).FirstOrDefault();
                V_HIS_SERVICE service = item.APPOINTMENT_EXAM_SERVICE_ID.HasValue ? HisServiceCFG.DATA_VIEW.Where(o => o.ID == item.APPOINTMENT_EXAM_SERVICE_ID).FirstOrDefault() : null;
                string content = String.Format(MOS.MANAGER.Base.MessageUtil.GetMessage(MOS.LibraryMessage.Message.Enum.AppointmentSchedule_BanCoLichHenTaiKhamVuiLongSapXepThoiGianDeCoMatDungNgay, param.LanguageCode)
                                                                                        , service != null ? service.SERVICE_NAME : ""
                                                                                        , Inventec.Common.DateTime.Convert.SystemDateTimeToDateString(appointmentDate)
                                                                                        , branch != null ? branch.BRANCH_NAME : "");
                var category = HpsNotificationSend.Category.TAI_KHAM;
                List<string> personCode = new List<string>();
                personCode.Add(item.PERSON_CODE);
                bool result = new HpsNotificationSend(new CommonParam()).Send(content, item.TREATMENT_CODE, personCode, category);
                if (result)
                {
                    Inventec.Common.Logging.LogSystem.Info(String.Format("Thanh cong gui thong bao"));
                }
            }
        }

    }
}
