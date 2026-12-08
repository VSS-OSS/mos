using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Integration.ZaloSms;
using MOS.Integration.ZaloSms.Gateway;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.ZaloGateway;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatment.AppointmentZaloReminder
{
    /// <summary>
    /// Central service for sending Zalo appointment reminder messages.
    /// Used by both the interactive API (SendAppointmentZalo) and the scheduled job (NotifyAppointment).
    /// Only updates HIS_TREATMENT.IS_APPOINTMENT_REMINDED on success; no per-message DB log (PA2).
    /// </summary>
    internal class ZaloAppointmentReminderService : BusinessBase
    {
        private const string TEMPLATE_KEY_APPOINTMENT_REMINDER = "APPOINTMENT_REMINDER";
        // Mã điều trị (cùng tên logical với luồng hóa đơn). Chỉ gửi khi có trong MOS.SMS.ZALO_TEMPLATE_PARAMS.
        private const string PARAM_KEY_MA_DIEU_TRI = "ma_dieu_tri";

        internal ZaloAppointmentReminderService() : base() { }
        internal ZaloAppointmentReminderService(CommonParam param) : base(param) { }

        /// <summary>
        /// Send Zalo for a list of treatments using the provided templateId (already validated by caller).
        /// Returns aggregated result. Updates IS_APPOINTMENT_REMINDED for each successful send.
        /// </summary>
        internal SendAppointmentZaloResultSDO SendForTreatmentList(List<long> treatmentIds, string templateIdOverride, bool markReminded = true)
        {
            SendAppointmentZaloResultSDO result = new SendAppointmentZaloResultSDO();
            if (treatmentIds == null || treatmentIds.Count == 0)
            {
                return result;
            }

            int zaloMode = ZaloGatewayProvider.Mode;
            if (!ZaloGatewayProvider.IsEnabled(zaloMode))
            {
                LogSystem.Warn("ZaloAppointmentReminderService: ZALO_MODE=" + zaloMode + " (off). Skip send.");
                result.TotalRequested = treatmentIds.Count;
                result.TotalFailed = treatmentIds.Count;
                foreach (var id in treatmentIds)
                {
                    result.Details.Add(new SendAppointmentZaloItemSDO
                    {
                        TreatmentId = id,
                        IsSuccess = false,
                        ErrorCode = "ZALO_OFF",
                        ErrorMessage = "Tính năng gửi Zalo nhắc tái khám chưa được bật"
                    });
                }
                return result;
            }

            string credentialErrorCode, credentialErrorMessage;
            if (!ZaloGatewayProvider.TryValidateCredentials(zaloMode, out credentialErrorCode, out credentialErrorMessage))
            {
                result.TotalRequested = treatmentIds.Count;
                result.TotalFailed = treatmentIds.Count;
                foreach (var id in treatmentIds)
                {
                    result.Details.Add(new SendAppointmentZaloItemSDO
                    {
                        TreatmentId = id,
                        IsSuccess = false,
                        ErrorCode = credentialErrorCode,
                        ErrorMessage = credentialErrorMessage
                    });
                }
                return result;
            }

            string templateId = !string.IsNullOrWhiteSpace(templateIdOverride)
                ? templateIdOverride
                : SmsCFG.GetTemplateIdsKey(TEMPLATE_KEY_APPOINTMENT_REMINDER);

            if (string.IsNullOrWhiteSpace(templateId))
            {
                result.TotalRequested = treatmentIds.Count;
                result.TotalFailed = treatmentIds.Count;
                foreach (var id in treatmentIds)
                {
                    result.Details.Add(new SendAppointmentZaloItemSDO
                    {
                        TreatmentId = id,
                        IsSuccess = false,
                        ErrorCode = "MISSING_TEMPLATE",
                        ErrorMessage = "Thiếu cấu hình template Zalo"
                    });
                }
                return result;
            }

            HisTreatmentViewFilterQuery filter = new HisTreatmentViewFilterQuery();
            filter.IDs = treatmentIds.Distinct().ToList();
            List<V_HIS_TREATMENT> treatments = new HisTreatmentGet().GetView(filter) ?? new List<V_HIS_TREATMENT>();
            Dictionary<long, V_HIS_TREATMENT> treatmentMap = treatments
                .GroupBy(t => t.ID)
                .ToDictionary(g => g.Key, g => g.First());

            ZaloGatewayProvider.WarnIfMissingParamMapping(zaloMode, SmsCFG.ZALO_TEMPLATE_PARAMS, "MOS.SMS.ZALO_TEMPLATE_PARAMS");

            IZaloMessageGateway gateway = null;
            try
            {
                gateway = ZaloGatewayProvider.Create(zaloMode);
            }
            catch (Exception ex)
            {
                // Cấu hình kết nối sai mà TryValidateCredentials chưa bắt: trả lỗi theo từng hồ sơ
                // (không để API trả Data rỗng khiến người dùng chỉ thấy "Xử lý thất bại").
                LogSystem.Error("ZaloAppointmentReminderService: khong dung duoc gateway " + ZaloGatewayProvider.GatewayName(zaloMode), ex);
                result.TotalRequested = treatmentIds.Count;
                result.TotalFailed = treatmentIds.Count;
                foreach (var id in treatmentIds)
                {
                    result.Details.Add(new SendAppointmentZaloItemSDO
                    {
                        TreatmentId = id,
                        IsSuccess = false,
                        ErrorCode = ZaloGatewayProvider.ERROR_INVALID_CONFIG,
                        ErrorMessage = "Không khởi tạo được kết nối " + ZaloGatewayProvider.GatewayName(zaloMode) + ", kiểm tra lại cấu hình: " + ex.Message
                    });
                }
                return result;
            }

            try
            {
                result.TotalRequested = treatmentIds.Count;

                foreach (var treatmentId in treatmentIds)
                {
                    SendAppointmentZaloItemSDO item = new SendAppointmentZaloItemSDO { TreatmentId = treatmentId };

                    V_HIS_TREATMENT treatment;
                    if (!treatmentMap.TryGetValue(treatmentId, out treatment))
                    {
                        item.IsSuccess = false;
                        item.ErrorCode = "NOT_FOUND";
                        item.ErrorMessage = "Không tìm thấy hồ sơ điều trị";
                        result.Details.Add(item);
                        result.TotalFailed++;
                        continue;
                    }

                    item.PatientCode = treatment.TDL_PATIENT_CODE;

                    string phone = PickFirstNonEmpty(
                        treatment.TDL_PATIENT_MOBILE,
                        treatment.TDL_PATIENT_PHONE,
                        treatment.TDL_PATIENT_RELATIVE_MOBILE,
                        treatment.TDL_PATIENT_RELATIVE_PHONE);

                    if (string.IsNullOrWhiteSpace(phone))
                    {
                        item.IsSuccess = false;
                        item.ErrorCode = "MISSING_PHONE";
                        item.ErrorMessage = "Bệnh nhân không có số điện thoại";
                        result.Details.Add(item);
                        result.TotalFailed++;
                        LogSystem.Info("ZaloAppointmentReminder: MISSING_PHONE for treatmentId=" + treatmentId);
                        continue;
                    }
                    item.Phone = phone;

                    DateTime appointmentDate = ResolveAppointmentDate(treatment);
                    string reExamDateStr = Inventec.Common.DateTime.Convert.SystemDateTimeToDateString(appointmentDate) ?? "";

                    // Giá trị sẵn có theo "logical key". Tên param THẬT của template do config
                    // MOS.SMS.ZALO_TEMPLATE_PARAMS quyết định (logical=ten_param_template).
                    // Chỉ gửi đúng các param được map trong config => khớp chính xác template, không thừa/thiếu.
                    Dictionary<string, string> available = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    available["ho_ten"] = Truncate(treatment.TDL_PATIENT_NAME, 30);
                    available["so_dien_thoai"] = Truncate(phone, 15);
                    available["ma_benh_nhan"] = treatment.TDL_PATIENT_CODE ?? "";
                    available["ngay_tai_kham"] = reExamDateStr;
                    available["khoa_kham"] = ResolveDepartmentName(treatment);
                    available[PARAM_KEY_MA_DIEU_TRI] = treatment.TREATMENT_CODE ?? "";

                    Dictionary<string, string> templateData = BuildTemplateData(available);

                    SendMessageRequest req = new SendMessageRequest();
                    req.PhoneNumber = phone;
                    req.TemplateId = templateId;
                    req.MessageType = MessageType.Zns;
                    req.UseUnicode = true;
                    req.TemplateData = templateData;

                    try
                    {
                        SendMessageResponse resp = gateway.SendMessageAsync(req).Result;
                        if (resp != null && resp.Success)
                        {
                            item.IsSuccess = true;
                            result.TotalSuccess++;
                            // Danh dau ngay sau moi benh nhan (khong doi het vong lap): lo lon co the vuot thoi gian
                            // chay cua 1 request web, khi do buoc danh dau cuoi vong lap khong chay va lan nhac sau gui trung.
                            // markReminded = false (cac moc nhac trung gian) -> KHONG set IS_APPOINTMENT_REMINDED,
                            // de cac moc nhac sau van tiep tuc gui; chi lan nhac cuoi cung moi danh dau da nhac.
                            if (markReminded)
                            {
                                MarkReminded(new List<long> { treatmentId });
                            }
                            LogSystem.Info(string.Format("ZaloAppointmentReminder OK. treatmentId={0}, phone={1}, msgId={2}", treatmentId, phone, resp.Id));
                        }
                        else
                        {
                            item.IsSuccess = false;
                            item.ErrorCode = resp != null ? resp.ErrorCode : "NO_RESPONSE";
                            item.ErrorMessage = resp != null ? resp.ErrorMessage : "Không nhận được phản hồi từ gateway";
                            result.TotalFailed++;
                            LogSystem.Error(string.Format("ZaloAppointmentReminder FAIL. treatmentId={0}, phone={1}, code={2}, msg={3}",
                                treatmentId, phone, item.ErrorCode, item.ErrorMessage));
                        }
                    }
                    catch (AggregateException agg)
                    {
                        Exception inner = agg.InnerException ?? agg;
                        item.IsSuccess = false;
                        item.ErrorCode = "EXCEPTION";
                        item.ErrorMessage = inner.Message;
                        result.TotalFailed++;
                        LogSystem.Error("ZaloAppointmentReminder exception treatmentId=" + treatmentId, inner);
                    }
                    catch (Exception ex)
                    {
                        item.IsSuccess = false;
                        item.ErrorCode = "EXCEPTION";
                        item.ErrorMessage = ex.Message;
                        result.TotalFailed++;
                        LogSystem.Error("ZaloAppointmentReminder exception treatmentId=" + treatmentId, ex);
                    }

                    result.Details.Add(item);
                }
            }
            finally
            {
                IDisposable disposable = gateway as IDisposable;
                if (disposable != null) disposable.Dispose();
            }

            return result;
        }

        /// <summary>
        /// Dựng template_data gửi sang gateway theo cấu hình MOS.SMS.ZALO_TEMPLATE_PARAMS.
        /// Mỗi entry config dạng logical=ten_param_template. CHỈ các param được map mới được gửi,
        /// nên bộ param khớp đúng template (không thừa param lạ, không thiếu param bắt buộc nếu đã map đủ).
        /// </summary>
        private static Dictionary<string, string> BuildTemplateData(Dictionary<string, string> available)
        {
            Dictionary<string, string> templateData = new Dictionary<string, string>();
            Dictionary<string, string> mapping = SmsCFG.ZALO_TEMPLATE_PARAMS;
            if (mapping != null && mapping.Count > 0)
            {
                foreach (var kv in mapping)
                {
                    string val;
                    available.TryGetValue(kv.Key, out val);
                    templateData[kv.Value] = val ?? "";
                }
            }
            else
            {
                // Chưa cấu hình mapping: gửi theo tên logical (hành vi cũ), giữ đúng 5 tên cũ.
                // ma_dieu_tri chỉ gửi khi có trong mapping, để tin của viện đang chạy không có thêm tham số lạ.
                foreach (var kv in available)
                {
                    if (string.Equals(kv.Key, PARAM_KEY_MA_DIEU_TRI, StringComparison.OrdinalIgnoreCase)) continue;
                    templateData[kv.Key] = kv.Value ?? "";
                }
            }
            return templateData;
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value ?? "";
            string trimmed = value.Trim();
            return trimmed.Length > maxLength ? trimmed.Substring(0, maxLength) : trimmed;
        }

        private static string PickFirstNonEmpty(params string[] candidates)
        {
            if (candidates == null) return null;
            foreach (var c in candidates)
            {
                if (!string.IsNullOrWhiteSpace(c)) return c.Trim();
            }
            return null;
        }

        private static DateTime ResolveAppointmentDate(V_HIS_TREATMENT treatment)
        {
            if (treatment != null && treatment.APPOINTMENT_DATE.HasValue)
            {
                DateTime? d = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(treatment.APPOINTMENT_DATE.Value);
                if (d.HasValue) return d.Value;
            }
            return DateTime.Today;
        }

        private static string ResolveDepartmentName(V_HIS_TREATMENT treatment)
        {
            if (treatment == null || string.IsNullOrWhiteSpace(treatment.APPOINTMENT_EXAM_ROOM_IDS)) return "";
            if (HisRoomCFG.DATA == null) return "";

            List<long> roomIds = treatment.APPOINTMENT_EXAM_ROOM_IDS.Split(',')
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => { long id; return long.TryParse(s.Trim(), out id) ? id : 0; })
                .Where(id => id > 0)
                .ToList();
            if (roomIds.Count == 0) return "";

            return string.Join(",", HisRoomCFG.DATA
                .Where(r => roomIds.Contains(r.ID) && !string.IsNullOrWhiteSpace(r.DEPARTMENT_NAME))
                .Select(r => r.DEPARTMENT_NAME)
                .Distinct());
        }

        /// <summary>
        /// Mark IS_APPOINTMENT_REMINDED = 1 for treatments where sending succeeded.
        /// Raw SQL UPDATE with IN clause to avoid pulling each entity through the entity update pipeline.
        /// </summary>
        private void MarkReminded(List<long> treatmentIds)
        {
            try
            {
                if (treatmentIds == null || treatmentIds.Count == 0) return;
                Dictionary<string, object> ps = new Dictionary<string, object>();
                string sql = "UPDATE HIS_TREATMENT SET IS_APPOINTMENT_REMINDED = 1 WHERE " + SqlBind.AddIn(ps, "ID", treatmentIds);
                if (!DAOWorker.SqlDAO.Execute(sql, ps))
                {
                    LogSystem.Error("ZaloAppointmentReminderService: UPDATE IS_APPOINTMENT_REMINDED failed for ids=" + string.Join(",", treatmentIds));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
