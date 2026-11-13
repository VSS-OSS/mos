using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    class SmsCFG
    {
        private const string MERCHANT_CODE_CFG = "MOS.SMS.MERCHANT_CODE";
        private const string SECURITY_CODE_CFG = "MOS.SMS.SECURITY_CODE";
        private const string SUBCLINICAL_RESULT_NOTIFY_REQUEST_ROOM_CODE_CFG = "MOS.SMS.SUBCLINICAL_RESULT_NOTIFY.REQUEST_ROOM_CODE";
        private const string SUBCLINICAL_RESULT_NOTIFY_START_TIME_CFG = "MOS.SMS.SUBCLINICAL_RESULT_NOTIFY.START_TIME";
        private const string SUBCLINICAL_RESULT_NOTIFY_DAY_NUM_CFG = "MOS.SMS.SUBCLINICAL_RESULT_NOTIFY.DAY_NUM";
        private const string SUBCLINICAL_RESULT_NOTIFY_MESSAGE_FORMAT_CFG = "MOS.SMS.SUBCLINICAL_RESULT_NOTIFY.MESSAGE_FORMAT";
        private const string SUBCLINICAL_RESULT_NOTIFY_RESULTING_MESSAGE_FORMAT_CFG = "MOS.SMS.SUBCLINICAL_RESULT_NOTIFY.RESULTING_MESSAGE_FORMAT";

        // Zalo integration configuration (see ZALO_SMS_INTEGRATION.md)
        private const string ZALO_ENABLE_CFG = "MOS.SMS.ZALO_ENABLE";               // true/false or 1/0
        private const string ZALO_API_BASE_URL_CFG = "MOS.SMS.ZALO_API_BASE_URL";   // https://zaloapi.conek.vn
        private const string CONEK_USERNAME_CFG = "MOS.SMS.CONEK_USERNAME";
        private const string CONEK_PASSWORD_CFG = "MOS.SMS.CONEK_PASSWORD";
        private const string ZALO_BRANDNAME_CFG = "MOS.SMS.ZALO_BRANDNAME";
        private const string ZALO_BRANDNAME_SMS_CFG = "MOS.SMS.ZALO_BRANDNAME_SMS";
        private const string ZALO_TEMPLATE_IDS_CFG = "MOS.SMS.ZALO_TEMPLATE_IDS";     // Template ID for Zalo notification
        private const string ZALO_TEMPLATE_PARAMS_CFG = "MOS.SMS.ZALO_TEMPLATE_PARAMS"; // Template Data params for Zalo notification
        private const string ZALO_TEMPLATE_PARAMS_INVOICE_CFG = "MOS.SMS.ZALO_TEMPLATE_PARAMS.INVOICE"; // Param mapping RIENG cho template hoa don (tach khoi tai kham)

        // PA2 additions
        private const string FNS_CONFIG_CFG = "MOS.SMS.FNS_CONFIG";                              // APP_ID=...|SECRET=...|BASE_URL=...
        private const string APPOINTMENT_ZALO_SCHEDULE_CFG = "MOS.HIS_TREATMENT.APPOINTMENT_ZALO_SCHEDULE"; // N;HH:mm|N;HH:mm

        // Zenify ZNS (ZALO_ENABLE = 3)
        private const string ZENIFY_CONFIG_CFG = "MOS.SMS.ZENIFY_CONFIG";       // API_KEY=...|API_SECRET=...|OA_ID=...|BASE_URL=...|PHONE_FORMAT=84|TIMEOUT=30|DLR=0|SEND_PATH=...
        private const string ZENIFY_TEMPLATES_CFG = "MOS.SMS.ZENIFY_TEMPLATES"; // [{"id":"...","name":"...","content":"...","quality":"..."}]
        private const string ZENIFY_API_SECRET_APP_SETTING = "MOS.SMS.ZENIFY_API_SECRET"; // appSettings cua MOS.API, dung khi ZENIFY_CONFIG khong co API_SECRET

        public const string RESULT_NOTIFY_MESSAGE_FORMAT_KEY__PATIENT_NAME = "<#PATIENT_NAME;>";
        public const string RESULT_NOTIFY_MESSAGE_FORMAT_KEY__AGE = "<#AGE;>";
        public const string RESULT_NOTIFY_MESSAGE_FORMAT_KEY__SERVICE_REQ_TYPE_NAME = "<#SERVICE_REQ_TYPE_NAME;>";
        public const string RESULT_NOTIFY_MESSAGE_FORMAT_KEY__EXECUTE_ROOM_NAME = "<#EXECUTE_ROOM_NAME;>";
        public const string RESULT_NOTIFY_MESSAGE_FORMAT_KEY__RESULTING_ORDER = "<#RESULTING_ORDER;>";

        private static string merchantCode;
        internal static string MERCHANT_CODE
        {
            get
            {
                if (String.IsNullOrWhiteSpace(merchantCode))
                {
                    merchantCode = ConfigUtil.GetStrConfig(MERCHANT_CODE_CFG);
                }
                return merchantCode;
            }
        }

        private static string securityCode;
        internal static string SECURITY_CODE
        {
            get
            {
                if (String.IsNullOrWhiteSpace(securityCode))
                {
                    securityCode = ConfigUtil.GetStrConfig(SECURITY_CODE_CFG);
                }
                return securityCode;
            }
        }

        private static string subclinicalResultNotifyMessageFormat;
        internal static string SUBCLINICAL_RESULT_NOTIFY_MESSAGE_FORMAT
        {
            get
            {
                if (String.IsNullOrWhiteSpace(subclinicalResultNotifyMessageFormat))
                {
                    subclinicalResultNotifyMessageFormat = ConfigUtil.GetStrConfig(SUBCLINICAL_RESULT_NOTIFY_MESSAGE_FORMAT_CFG);
                }
                return subclinicalResultNotifyMessageFormat;
            }
        }

        private static string subclinicalResultNotifyResultingMessageFormat;
        internal static string SUBCLINICAL_RESULT_NOTIFY_RESULTING_MESSAGE_FORMAT
        {
            get
            {
                if (String.IsNullOrWhiteSpace(subclinicalResultNotifyResultingMessageFormat))
                {
                    subclinicalResultNotifyResultingMessageFormat = ConfigUtil.GetStrConfig(SUBCLINICAL_RESULT_NOTIFY_RESULTING_MESSAGE_FORMAT_CFG);
                }
                return subclinicalResultNotifyResultingMessageFormat;
            }
        }

        private static List<long> subclinicalResultNotifyRequestRoomIds;
        public static List<long> SUBCLINICAL_RESULT_NOTIFY_REQUEST_ROOM_IDS
        {
            get
            {
                if (subclinicalResultNotifyRequestRoomIds == null)
                {
                    subclinicalResultNotifyRequestRoomIds = GetIds(SUBCLINICAL_RESULT_NOTIFY_REQUEST_ROOM_CODE_CFG);
                }
                return subclinicalResultNotifyRequestRoomIds;
            }
        }

        private static int? subclinicalResultNotifyDayNum;
        public static int SUBCLINICAL_RESULT_NOTIFY_DAY_NUM
        {
            get
            {
                if (!subclinicalResultNotifyDayNum.HasValue)
                {
                    subclinicalResultNotifyDayNum = ConfigUtil.GetIntConfig(SUBCLINICAL_RESULT_NOTIFY_DAY_NUM_CFG);
                }
                return subclinicalResultNotifyDayNum.Value;
            }
        }

        private static long? subclinicalResultNotifyStartTime;
        public static long SUBCLINICAL_RESULT_NOTIFY_START_TIME
        {
            get
            {
                if (!subclinicalResultNotifyStartTime.HasValue)
                {
                    subclinicalResultNotifyStartTime = ConfigUtil.GetLongConfig(SUBCLINICAL_RESULT_NOTIFY_START_TIME_CFG);
                }
                return subclinicalResultNotifyStartTime.Value;
            }
        }

        // Zalo flags and connection settings.
        // ZALO_MODE: 0=Off, 1=OneSMS (CONEK), 2=FNS ZNS (FPT), 3=Zenify ZNS. Backward-compat bool ZALO_ENABLE = che do dang ho tro.
        private static int? zaloMode;
        public static int ZALO_MODE
        {
            get
            {
                if (!zaloMode.HasValue)
                {
                    string cfg = ConfigUtil.GetStrConfig(ZALO_ENABLE_CFG);
                    int mode = 0;
                    if (!string.IsNullOrWhiteSpace(cfg))
                    {
                        int parsed;
                        if (int.TryParse(cfg.Trim(), out parsed))
                        {
                            mode = parsed;
                        }
                        else if (cfg.Equals("true", StringComparison.OrdinalIgnoreCase))
                        {
                            mode = 1; // legacy "true" => OneSMS
                        }
                    }
                    zaloMode = mode;
                }
                return zaloMode.Value;
            }
        }

        public static bool ZALO_ENABLE
        {
            get { return MOS.Integration.ZaloSms.Gateway.ZaloGatewayFactory.IsSupportedMode(ZALO_MODE); }
        }

        private static string zaloApiBaseUrl;
        internal static string ZALO_API_BASE_URL
        {
            get
            {
                if (String.IsNullOrWhiteSpace(zaloApiBaseUrl))
                {
                    zaloApiBaseUrl = ConfigUtil.GetStrConfig(ZALO_API_BASE_URL_CFG);
                }
                return zaloApiBaseUrl;
            }
        }

        private static string conekUsername;
        internal static string CONEK_USERNAME
        {
            get
            {
                if (String.IsNullOrWhiteSpace(conekUsername))
                {
                    conekUsername = ConfigUtil.GetStrConfig(CONEK_USERNAME_CFG);
                }
                return conekUsername;
            }
        }

        private static string conekPassword;
        internal static string CONEK_PASSWORD
        {
            get
            {
                if (String.IsNullOrWhiteSpace(conekPassword))
                {
                    conekPassword = ConfigUtil.GetStrConfig(CONEK_PASSWORD_CFG);
                }
                return conekPassword;
            }
        }

        private static string zaloBrandName;
        internal static string ZALO_BRANDNAME
        {
            get
            {
                if (String.IsNullOrWhiteSpace(zaloBrandName))
                {
                    zaloBrandName = ConfigUtil.GetStrConfig(ZALO_BRANDNAME_CFG);
                }
                return zaloBrandName;
            }
        }

        private static string zaloBrandNameSms;
        internal static string ZALO_BRANDNAME_SMS
        {
            get
            {
                if (String.IsNullOrWhiteSpace(zaloBrandNameSms))
                {
                    zaloBrandNameSms = ConfigUtil.GetStrConfig(ZALO_BRANDNAME_SMS_CFG);
                }
                return zaloBrandNameSms;
            }
        }

        private static Dictionary<string, string> zaloTemplateIds;
        internal static Dictionary<string, string> ZALO_TEMPLATE_IDS
        {
            get
            {
                if (zaloTemplateIds == null)
                {
                    zaloTemplateIds = ParsePairs(ZALO_TEMPLATE_IDS_CFG, ConfigUtil.GetStrConfig(ZALO_TEMPLATE_IDS_CFG));
                }
                return zaloTemplateIds;
            }
        }
        internal static string GetTemplateIdsKey(string logicalKey)
        {
            var dict = SmsCFG.ZALO_TEMPLATE_IDS;
            string v;
            return dict != null
                && dict.TryGetValue(logicalKey, out v)
                && !string.IsNullOrWhiteSpace(v)
                ? v
                : null;
        }

        private static Dictionary<string,string> zaloTemplateParams;
        internal static Dictionary<string,string> ZALO_TEMPLATE_PARAMS
        {
            get
            {
                if (zaloTemplateParams == null)
                {
                    zaloTemplateParams = ParsePairs(ZALO_TEMPLATE_PARAMS_CFG, ConfigUtil.GetStrConfig(ZALO_TEMPLATE_PARAMS_CFG));
                }
                return zaloTemplateParams;
            }
        }
        internal static string GetTemplateParamsKey(string logicalKey)
        {
            var dict = SmsCFG.ZALO_TEMPLATE_PARAMS;
            string v;
            return dict != null
                && dict.TryGetValue(logicalKey, out v)
                && !string.IsNullOrWhiteSpace(v)
                ? v
                : logicalKey;
        }

        // Param mapping RIENG cho template hoa don. Rong => service dung mac dinh (ho_ten/ma_dieu_tri/ma_tra_cuu).
        private static Dictionary<string, string> zaloTemplateParamsInvoice;
        internal static Dictionary<string, string> ZALO_TEMPLATE_PARAMS_INVOICE
        {
            get
            {
                if (zaloTemplateParamsInvoice == null)
                {
                    zaloTemplateParamsInvoice = ParsePairs(ZALO_TEMPLATE_PARAMS_INVOICE_CFG, ConfigUtil.GetStrConfig(ZALO_TEMPLATE_PARAMS_INVOICE_CFG));
                }
                return zaloTemplateParamsInvoice;
            }
        }

        /// <summary>
        /// Tach "KEY=VALUE|KEY=VALUE" an toan cho cac khoa mau tin / tham so: cat toi da 2 phan, bo khoang trang,
        /// bo cap sai (thieu dau bang, khoa hoac gia tri rong, dau | thua), trung khoa thi cap sau thang. Khoa phan biet hoa thuong.
        /// Moi lan bo qua hoac ghi de 1 cap deu ghi log canh bao kem ten khoa cau hinh de tra ve sau.
        /// Chuoi rong => null. Co gia tri nhung khong cap nao hop le => dictionary rong (van duoc cache, khong tach va ghi log lai moi lan doc).
        /// (FE TreatmentAppointment xem truoc mau tin cung tach theo quy tac nay.)
        /// </summary>
        private static Dictionary<string, string> ParsePairs(string configKey, string raw)
        {
            if (String.IsNullOrWhiteSpace(raw)) return null;
            var result = new Dictionary<string, string>();
            foreach (var entry in raw.Split('|'))
            {
                var parts = entry.Split(new char[] { '=' }, 2);
                string key = parts[0].Trim();
                string val = parts.Length == 2 ? parts[1].Trim() : "";
                if (parts.Length != 2 || key.Length == 0 || val.Length == 0)
                {
                    LogSystem.Warn("SmsCFG: " + configKey + " bo qua doan sai dinh dang '" + entry + "' (can dang TEN=gia_tri, khong de dau | thua)");
                    continue;
                }
                string old;
                if (result.TryGetValue(key, out old))
                {
                    LogSystem.Warn("SmsCFG: " + configKey + " trung ten '" + key + "', dung gia tri sau '" + val + "' thay cho '" + old + "'");
                }
                result[key] = val;
            }
            return result;
        }
        // FNS ZNS gateway config (single grouped key: APP_ID=...|SECRET=...|BASE_URL=...)
        private static Dictionary<string, string> fnsConfig;
        internal static Dictionary<string, string> FNS_CONFIG
        {
            get
            {
                if (fnsConfig == null)
                {
                    fnsConfig = ParseFnsConfig(ConfigUtil.GetStrConfig(FNS_CONFIG_CFG));
                }
                return fnsConfig;
            }
        }

        internal static string FNS_APP_ID { get { return GetFnsValue("APP_ID"); } }
        internal static string FNS_SECRET_KEY { get { return GetFnsValue("SECRET"); } }
        internal static string FNS_BASE_URL
        {
            get
            {
                string v = GetFnsValue("BASE_URL");
                return string.IsNullOrWhiteSpace(v) ? "https://api-fns.fpt.work" : v;
            }
        }

        private static string GetFnsValue(string key)
        {
            var dict = FNS_CONFIG;
            if (dict == null) return null;
            string v;
            return dict.TryGetValue(key, out v) ? v : null;
        }

        private static Dictionary<string, string> ParseFnsConfig(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var entries = raw.Split('|');
            foreach (var entry in entries)
            {
                if (string.IsNullOrWhiteSpace(entry)) continue;
                int idx = entry.IndexOf('=');
                if (idx <= 0) continue;
                string key = entry.Substring(0, idx).Trim();
                string val = entry.Substring(idx + 1).Trim();
                if (string.IsNullOrEmpty(key)) continue;
                result[key] = val;
            }
            return result.Count > 0 ? result : null;
        }

        // Zenify ZNS gateway config (1 khoa gop cung kieu FNS_CONFIG). Co "da nap" de khong doc lai khi gia tri rong.
        private static bool zenifyConfigLoaded;
        private static Dictionary<string, string> zenifyConfig;
        internal static Dictionary<string, string> ZENIFY_CONFIG
        {
            get
            {
                if (!zenifyConfigLoaded)
                {
                    zenifyConfig = ParseFnsConfig(ConfigUtil.GetStrConfig(ZENIFY_CONFIG_CFG));
                    zenifyConfigLoaded = true;
                }
                return zenifyConfig;
            }
        }

        internal static string ZENIFY_API_KEY { get { return GetZenifyValue("API_KEY"); } }
        internal static string ZENIFY_API_SECRET
        {
            get
            {
                // Cho phep dat API_SECRET o appSettings cua MOS.API thay vi HIS_CONFIG (FE tai toan bo HIS_CONFIG ve may tram).
                string v = GetZenifyValue("API_SECRET");
                return string.IsNullOrWhiteSpace(v)
                    ? System.Configuration.ConfigurationManager.AppSettings[ZENIFY_API_SECRET_APP_SETTING]
                    : v;
            }
        }
        internal static string ZENIFY_OA_ID { get { return GetZenifyValue("OA_ID"); } }
        internal static string ZENIFY_BASE_URL { get { return GetZenifyValue("BASE_URL"); } }
        internal static string ZENIFY_PHONE_FORMAT { get { return GetZenifyValue("PHONE_FORMAT"); } }
        internal static int ZENIFY_TIMEOUT { get { return GetZenifyIntValue("TIMEOUT"); } }
        internal static string ZENIFY_TIMEOUT_TEXT { get { return GetZenifyValue("TIMEOUT"); } }
        // Tuy chon: duong dan gui tin (mac dinh v1/zalo/send-zns), de Zenify doi phien ban API thi chi sua cau hinh.
        internal static string ZENIFY_SEND_PATH { get { return GetZenifyValue("SEND_PATH"); } }
        internal static int ZENIFY_DLR { get { return GetZenifyIntValue("DLR"); } }

        private static string GetZenifyValue(string key)
        {
            var dict = ZENIFY_CONFIG;
            if (dict == null) return null;
            string v;
            return dict.TryGetValue(key, out v) && !string.IsNullOrWhiteSpace(v) ? v : null;
        }

        private static int GetZenifyIntValue(string key)
        {
            int v;
            return int.TryParse(GetZenifyValue(key), out v) ? v : 0;
        }

        // Danh sach mau tin Zenify (JSON) cho popup chon mau. Co "da nap" de khong doc lai khi gia tri rong.
        private static bool zenifyTemplatesLoaded;
        private static string zenifyTemplates;
        internal static string ZENIFY_TEMPLATES
        {
            get
            {
                if (!zenifyTemplatesLoaded)
                {
                    zenifyTemplates = ConfigUtil.GetStrConfig(ZENIFY_TEMPLATES_CFG);
                    zenifyTemplatesLoaded = true;
                }
                return zenifyTemplates;
            }
        }

        // Multi-slot scheduler for Zalo appointment reminders: N;HH:mm|N;HH:mm
        public class AppointmentZaloSlot
        {
            public int DaysBefore { get; set; }
            public int Hour { get; set; }
            public int Minute { get; set; }
        }

        private static List<AppointmentZaloSlot> appointmentZaloSchedule;
        public static List<AppointmentZaloSlot> APPOINTMENT_ZALO_SCHEDULE
        {
            get
            {
                if (appointmentZaloSchedule == null)
                {
                    appointmentZaloSchedule = ParseSchedule(ConfigUtil.GetStrConfig(APPOINTMENT_ZALO_SCHEDULE_CFG));
                }
                return appointmentZaloSchedule;
            }
        }

        private static List<AppointmentZaloSlot> ParseSchedule(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return new List<AppointmentZaloSlot>();
            var slots = new List<AppointmentZaloSlot>();
            foreach (var token in raw.Split('|'))
            {
                if (string.IsNullOrWhiteSpace(token)) continue;
                var parts = token.Split(';');
                if (parts.Length != 2) continue;
                int n;
                if (!int.TryParse(parts[0].Trim(), out n) || n < 0) continue;
                var hm = parts[1].Trim().Split(':');
                if (hm.Length != 2) continue;
                int h, m;
                if (!int.TryParse(hm[0], out h) || h < 0 || h > 23) continue;
                if (!int.TryParse(hm[1], out m) || m < 0 || m > 59) continue;
                slots.Add(new AppointmentZaloSlot { DaysBefore = n, Hour = h, Minute = m });
            }
            return slots;
        }

        private static List<long> GetIds(string code)
        {
            List<long> result = null;
            try
            {
                List<string> codes = ConfigUtil.GetStrConfigs(code);
                if (codes != null)
                {
                    result = HisRoomCFG.DATA.Where(o => codes.Contains(o.ROOM_CODE)).Select(o => o.ID).ToList();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        internal const string RESPONSE_CODE__SUCCESS = "00";

        public static void Reload()
        {
            // Xoa bo dem TRUOC: neu doan doc lai ben duoi loi (cau hinh sai dinh dang) thi gia tri moi
            // van duoc doc lai o lan truy cap sau, khong bi ket gia tri cu.
            zaloMode = null;
            zaloTemplateIds = null;
            zaloTemplateParams = null;
            zaloTemplateParamsInvoice = null;
            fnsConfig = null;
            appointmentZaloSchedule = null;
            zenifyConfig = null;
            zenifyConfigLoaded = false;
            zenifyTemplates = null;
            zenifyTemplatesLoaded = false;

            securityCode = ConfigUtil.GetStrConfig(SECURITY_CODE_CFG);
            merchantCode = ConfigUtil.GetStrConfig(MERCHANT_CODE_CFG);
            subclinicalResultNotifyRequestRoomIds = GetIds(SUBCLINICAL_RESULT_NOTIFY_REQUEST_ROOM_CODE_CFG);
            subclinicalResultNotifyDayNum = ConfigUtil.GetIntConfig(SUBCLINICAL_RESULT_NOTIFY_DAY_NUM_CFG);
            subclinicalResultNotifyStartTime = ConfigUtil.GetLongConfig(SUBCLINICAL_RESULT_NOTIFY_START_TIME_CFG);
            subclinicalResultNotifyMessageFormat = ConfigUtil.GetStrConfig(SUBCLINICAL_RESULT_NOTIFY_MESSAGE_FORMAT_CFG);
            subclinicalResultNotifyResultingMessageFormat = ConfigUtil.GetStrConfig(SUBCLINICAL_RESULT_NOTIFY_RESULTING_MESSAGE_FORMAT_CFG);

            // reload Zalo settings
            zaloApiBaseUrl = ConfigUtil.GetStrConfig(ZALO_API_BASE_URL_CFG);
            conekUsername = ConfigUtil.GetStrConfig(CONEK_USERNAME_CFG);
            conekPassword = ConfigUtil.GetStrConfig(CONEK_PASSWORD_CFG);
            zaloBrandName = ConfigUtil.GetStrConfig(ZALO_BRANDNAME_CFG);
            zaloBrandNameSms = ConfigUtil.GetStrConfig(ZALO_BRANDNAME_SMS_CFG);
            zaloTemplateIds = ParsePairs(ZALO_TEMPLATE_IDS_CFG, ConfigUtil.GetStrConfig(ZALO_TEMPLATE_IDS_CFG));
            zaloTemplateParams = ParsePairs(ZALO_TEMPLATE_PARAMS_CFG, ConfigUtil.GetStrConfig(ZALO_TEMPLATE_PARAMS_CFG));
        }
    }
}
