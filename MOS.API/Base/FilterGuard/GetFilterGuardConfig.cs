using Inventec.Common.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Web.Hosting;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;

namespace MOS.API.Base.FilterGuard
{
    /// <summary>
    /// Mức xử lý khi một api nghiệp vụ bị gọi mà KHÔNG có điều kiện lọc.
    /// </summary>
    public enum GuardMode
    {
        /// <summary>Tắt hoàn toàn, không kiểm tra gì.</summary>
        Off = 0,
        /// <summary>Chỉ ghi log, vẫn trả dữ liệu như cũ. Dùng để dò xem client nào đang gọi rỗng.</summary>
        Warn = 1,
        /// <summary>Chặn: ép filter về vô nghiệm nên api trả danh sách rỗng.</summary>
        Enforce = 2
    }

    /// <summary>
    /// Một dòng khai báo trong GetFilterGuard.json: một controller nghiệp vụ cần bắt buộc có điều kiện lọc.
    /// </summary>
    public class GetFilterGuardRule
    {
        /// <summary>
        /// Tên controller, KHÔNG kèm hậu tố "Controller" (ví dụ: "HisSereServ").
        /// </summary>
        public string Controller { get; set; }

        /// <summary>
        /// Danh sách action áp dụng. Để trống hoặc ["*"] là áp dụng cho mọi action của controller.
        ///
        /// Khai được NHIỀU dòng cho cùng một controller: dòng ghi đích danh action thắng dòng "*".
        /// Nhờ vậy khai đặc thù một api mà không phải liệt kê lại các action còn lại. Ví dụ
        /// HisSereServ có 18 api view, muốn siết riêng GetView8 thì thêm một dòng Actions ["GetView8"]
        /// bên cạnh dòng "*" đang có.
        /// </summary>
        public List<string> Actions { get; set; }

        /// <summary>
        /// Nếu khai báo, chỉ các trường trong danh sách này mới được coi là điều kiện lọc hợp lệ.
        /// Dùng cho bảng cực lớn: ví dụ HIS_SERE_SERV chỉ cho lọc theo TREATMENT_ID / SERVICE_REQ_ID /
        /// khoảng thời gian, chứ lọc theo AMOUNT thì tuy có sinh mệnh đề WHERE nhưng cột đó không có
        /// index nên vẫn là quét toàn bảng.
        /// Để trống = mọi trường không nằm trong NonSelectiveFields đều được tính.
        ///
        /// Đây là quyết định CHÍNH SÁCH (chấp nhận cho lọc theo cột nào), không phải dữ liệu suy ra
        /// được từ code - khác với việc phát hiện trường chết, cái đó guard tự làm ở runtime.
        /// </summary>
        public List<string> RequireAny { get; set; }

        /// <summary>
        /// Các trường bổ sung KHÔNG được tính là điều kiện lọc, chỉ với các action mà dòng khai này
        /// phủ tới.
        ///
        /// Lưu ý: KHÔNG cần dùng nó để liệt kê các trường mà Query() không đọc (trường "chết") -
        /// guard đã tự phát hiện ở runtime theo từng api và luôn khớp với code hiện tại.
        /// Chỉ dùng khi muốn CHỦ ĐỘNG loại một trường mà Query() vẫn đọc.
        /// </summary>
        public List<string> ExtraNonSelectiveFields { get; set; }

        /// <summary>
        /// Ghi chú cho người bảo trì, không ảnh hưởng tới xử lý.
        /// </summary>
        public string Note { get; set; }
    }

    /// <summary>
    /// Toàn bộ cấu hình đọc từ App_Data\GetFilterGuard.json.
    /// </summary>
    public class GetFilterGuardSettings
    {
        /// <summary>Off / Warn / Enforce. Có thể bị ghi đè bởi appSetting MOS.API.GetFilterGuard.Mode.</summary>
        public string Mode { get; set; }

        /// <summary>
        /// true = chỉ soi các action có tên bắt đầu bằng "Get". Bỏ trống cũng là true.
        /// Đặt false nếu muốn soi cả action đọc có tên khác.
        /// </summary>
        public bool? OnlyGetActions { get; set; }

        /// <summary>
        /// true (mặc định khi bỏ trống) = kiểm luôn xem các trường client gửi lên có THỰC SỰ sinh ra
        /// điều kiện trong Query() của api đó hay không.
        ///
        /// Vì sao cần: FilterBase mang sẵn một loạt trường dùng chung (CREATOR, MODIFIER, CN_WORD,
        /// CREATE_TIME_FROM/TO...) nhưng KHÔNG phải Query() nào cũng đọc chúng. Ví dụ đã đo được:
        /// HisSereServView8FilterQuery và HisSereServView14FilterQuery bỏ qua cả 4 trường thời gian,
        /// CREATOR, MODIFIER và CN_WORD. Client gửi đúng mấy trường đó thì tên trường trông như có
        /// điều kiện lọc, nhưng xuống tới DB vẫn là không có mệnh đề WHERE nào - tức vẫn quét toàn bảng.
        ///
        /// Đặt false để quay về cách xét theo tên trường (nhẹ hơn nhưng có lỗ hổng vừa nêu).
        /// </summary>
        public bool? VerifyEffectiveCondition { get; set; }

        /// <summary>
        /// Các trường KHÔNG được tính là điều kiện lọc, dù client có truyền lên.
        /// Đây là các cờ mặc định client nào cũng gửi (IS_ACTIVE, IS_DELETE), trường sắp xếp,
        /// trường chọn cột trả về, và ngữ cảnh phân quyền dữ liệu.
        /// </summary>
        public List<string> NonSelectiveFields { get; set; }

        /// <summary>Danh sách controller nghiệp vụ cần bắt buộc có điều kiện lọc.</summary>
        public List<GetFilterGuardRule> Rules { get; set; }

        //Dựng sẵn khi nạp cấu hình để mỗi request chỉ tra HashSet/Dictionary, không quét List
        [JsonIgnore]
        internal GuardMode ResolvedMode { get; set; }
        [JsonIgnore]
        internal HashSet<string> NonSelectiveSet { get; set; }
        /// <summary>
        /// Nhiều dòng khai được cho CÙNG một controller, để khai riêng theo từng action.
        /// Ví dụ: một dòng cho "GetView8" siết theo RequireAny, một dòng "*" cho các action còn lại.
        /// Lúc tra, dòng khai đích danh action thắng dòng "*" - xem GetFilterGuard.FindRule.
        /// </summary>
        [JsonIgnore]
        internal Dictionary<string, List<GetFilterGuardRule>> RulesByController { get; set; }

        //Hai cờ dạng bool? nên phải chốt giá trị một lần: bỏ trống trong file json = bật.
        //Nếu dùng bool thường thì thiếu khoá trong json sẽ thành false - im lặng đổi hành vi guard.
        [JsonIgnore]
        internal bool OnlyGetActionsResolved { get; set; }
        [JsonIgnore]
        internal bool VerifyEffectiveConditionResolved { get; set; }

        internal void Build(GuardMode modeOverride, bool hasModeOverride)
        {
            this.NonSelectiveSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (this.NonSelectiveFields != null)
            {
                foreach (string field in this.NonSelectiveFields)
                {
                    if (!string.IsNullOrWhiteSpace(field))
                    {
                        this.NonSelectiveSet.Add(field.Trim());
                    }
                }
            }

            this.RulesByController =
                new Dictionary<string, List<GetFilterGuardRule>>(StringComparer.OrdinalIgnoreCase);
            if (this.Rules != null)
            {
                foreach (GetFilterGuardRule rule in this.Rules)
                {
                    if (rule == null || string.IsNullOrWhiteSpace(rule.Controller))
                    {
                        continue;
                    }
                    string controller = rule.Controller.Trim();
                    List<GetFilterGuardRule> list;
                    if (!this.RulesByController.TryGetValue(controller, out list))
                    {
                        list = new List<GetFilterGuardRule>();
                        this.RulesByController[controller] = list;
                    }
                    list.Add(rule);
                }
            }

            //Hai dòng "*" cho cùng một controller là khai nhập nhằng: dòng nào thắng phụ thuộc thứ tự
            //trong file, tức người đọc file không đoán được hành vi. Báo để sửa.
            foreach (KeyValuePair<string, List<GetFilterGuardRule>> entry in this.RulesByController)
            {
                int wildcards = 0;
                foreach (GetFilterGuardRule rule in entry.Value)
                {
                    if (IsWildcardRule(rule))
                    {
                        wildcards++;
                    }
                }
                if (wildcards > 1)
                {
                    LogSystem.Warn("MOS.API.GetFilterGuard: controller " + entry.Key + " co " + wildcards
                        + " dong khai ap dung cho MOI action. Chi nen co mot; cac dong con lai phai ghi ro"
                        + " Actions. Hien tai dong dau tien se duoc dung.");
                }
            }

            this.ResolvedMode = hasModeOverride ? modeOverride : ParseMode(this.Mode, GuardMode.Off);
            this.OnlyGetActionsResolved = this.OnlyGetActions != false;
            this.VerifyEffectiveConditionResolved = this.VerifyEffectiveCondition != false;
        }

        /// <summary>
        /// Dòng khai áp dụng cho mọi action của controller (Actions bỏ trống hoặc có "*").
        /// </summary>
        internal static bool IsWildcardRule(GetFilterGuardRule rule)
        {
            if (rule.Actions == null || rule.Actions.Count == 0)
            {
                return true;
            }
            foreach (string action in rule.Actions)
            {
                if (!string.IsNullOrWhiteSpace(action) && action.Trim() == "*")
                {
                    return true;
                }
            }
            return false;
        }

        internal static GuardMode ParseMode(string value, GuardMode defaultValue)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return defaultValue;
            }
            value = value.Trim();
            if (value.Equals("Off", StringComparison.OrdinalIgnoreCase) || value == "0")
            {
                return GuardMode.Off;
            }
            if (value.Equals("Warn", StringComparison.OrdinalIgnoreCase) || value == "1")
            {
                return GuardMode.Warn;
            }
            if (value.Equals("Enforce", StringComparison.OrdinalIgnoreCase) || value == "2")
            {
                return GuardMode.Enforce;
            }
            LogSystem.Warn("MOS.API.GetFilterGuard: gia tri Mode khong hop le: " + value
                + ". Cho phep Off / Warn / Enforce. Dung mac dinh " + defaultValue + ".");
            return defaultValue;
        }

        /// <summary>Cấu hình rỗng, dùng khi thiếu file hoặc file lỗi: guard tắt, api chạy y như trước.</summary>
        internal static GetFilterGuardSettings Disabled()
        {
            GetFilterGuardSettings settings = new GetFilterGuardSettings();
            settings.Mode = "Off";
            settings.OnlyGetActions = true;
            settings.NonSelectiveFields = new List<string>();
            settings.Rules = new List<GetFilterGuardRule>();
            settings.Build(GuardMode.Off, true);
            return settings;
        }
    }

    /// <summary>
    /// Nạp và giữ cache cấu hình guard.
    ///
    /// Nguồn cấu hình: App_Data\GetFilterGuard.json (sửa file là có hiệu lực sau ReloadSeconds,
    /// KHÔNG cần build lại, KHÔNG cần recycle app pool).
    ///
    /// Cấu hình trong Web.config (appSettings) - ưu tiên cao hơn file json:
    ///   MOS.API.GetFilterGuard.Enable         1 = bật, 0 = tắt (mặc định 1)
    ///   MOS.API.GetFilterGuard.Mode           Off / Warn / Enforce - ghi đè Mode trong file json
    ///   MOS.API.GetFilterGuard.ReloadSeconds  chu kỳ kiểm tra file json có thay đổi (mặc định 60)
    /// </summary>
    internal static class GetFilterGuardConfig
    {
        private const string ConfigVirtualPath = "~/App_Data/GetFilterGuard.json";

        private static readonly bool enable = ReadEnable();
        private static readonly int reloadSeconds = ReadReloadSeconds();
        private static readonly object syncRoot = new object();

        //Dung chung mot the hien "tat guard" cho moi request: no chi doc, khong bao gio bi sua.
        //Neu tao moi moi luot goi thi nhanh Enable = 0 se cap phat mot object + HashSet + Dictionary
        //cho TUNG request - dung ngay tren duong lui nhanh khi he thong dang co su co.
        private static readonly GetFilterGuardSettings disabled = GetFilterGuardSettings.Disabled();

        private static GetFilterGuardSettings current = null;
        private static DateTime nextCheckUtc = DateTime.MinValue;
        private static DateTime fileStampUtc = DateTime.MinValue;
        private static bool missingFileLogged = false;

        /// <summary>
        /// Cấu hình đang có hiệu lực. Không bao giờ trả về null.
        /// </summary>
        internal static GetFilterGuardSettings Current
        {
            get
            {
                if (!enable)
                {
                    return disabled;
                }

                GetFilterGuardSettings snapshot = current;
                if (snapshot != null && DateTime.UtcNow < nextCheckUtc)
                {
                    return snapshot;
                }

                lock (syncRoot)
                {
                    if (current != null && DateTime.UtcNow < nextCheckUtc)
                    {
                        return current;
                    }
                    nextCheckUtc = DateTime.UtcNow.AddSeconds(reloadSeconds);
                    current = Load(current);
                    return current;
                }
            }
        }

        private static GetFilterGuardSettings Load(GetFilterGuardSettings fallback)
        {
            try
            {
                string path = HostingEnvironment.MapPath(ConfigVirtualPath);
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                {
                    if (!missingFileLogged)
                    {
                        missingFileLogged = true;
                        LogSystem.Warn("MOS.API.GetFilterGuard: khong thay file cau hinh " + ConfigVirtualPath
                            + " => guard TAT, cac api get giu nguyen hanh vi cu.");
                    }
                    return disabled;
                }

                DateTime stamp = File.GetLastWriteTimeUtc(path);
                if (fallback != null && stamp == fileStampUtc)
                {
                    return fallback;
                }

                string json = File.ReadAllText(path);
                GetFilterGuardSettings settings = JsonConvert.DeserializeObject<GetFilterGuardSettings>(json);
                if (settings == null)
                {
                    LogSystem.Warn("MOS.API.GetFilterGuard: file cau hinh rong hoac khong doc duoc => guard TAT.");
                    return disabled;
                }

                GuardMode modeOverride = GuardMode.Off;
                string rawOverride = ConfigurationManager.AppSettings["MOS.API.GetFilterGuard.Mode"];
                bool hasOverride = !string.IsNullOrWhiteSpace(rawOverride);
                if (hasOverride)
                {
                    modeOverride = GetFilterGuardSettings.ParseMode(rawOverride, GuardMode.Off);
                }

                settings.Build(modeOverride, hasOverride);
                fileStampUtc = stamp;
                missingFileLogged = false;

                LogSystem.Info("MOS.API.GetFilterGuard: da nap cau hinh. Mode=" + settings.ResolvedMode
                    + ", so controller duoc bao ve=" + settings.RulesByController.Count
                    + ", so truong khong tinh la dieu kien loc=" + settings.NonSelectiveSet.Count + ".");
                WarnUnknownControllers(settings);
                return settings;
            }
            catch (Exception ex)
            {
                //Cấu hình sai KHÔNG được phép làm chết api: giữ cấu hình cũ, không có thì tắt guard
                LogSystem.Error("MOS.API.GetFilterGuard: loi khi nap cau hinh => giu cau hinh truoc do / tat guard.", ex);
                return fallback != null ? fallback : disabled;
            }
        }

        /// <summary>
        /// Đối chiếu tên controller khai trong file json với danh sách controller thật của Web API.
        ///
        /// Vì sao cần: guard hoạt động theo cơ chế whitelist, tên nào không có trong danh sách thì bỏ qua.
        /// Nên viết sai một chữ (hoặc để nguyên hậu tố "Controller") sẽ KHÔNG sinh lỗi gì cả — guard chỉ
        /// lặng lẽ không áp dụng cho bảng đó, và người khai tưởng là đã bảo vệ xong.
        /// </summary>
        private static void WarnUnknownControllers(GetFilterGuardSettings settings)
        {
            try
            {
                if (settings.RulesByController.Count == 0)
                {
                    return;
                }

                HttpConfiguration configuration = GlobalConfiguration.Configuration;
                if (configuration == null)
                {
                    return;
                }
                IHttpControllerSelector selector = configuration.Services.GetHttpControllerSelector();
                if (selector == null)
                {
                    return;
                }
                IDictionary<string, HttpControllerDescriptor> mapping = selector.GetControllerMapping();

                //Danh sách rỗng nghĩa là Web API chưa dựng xong bảng controller => không đủ căn cứ
                //để kết luận tên nào sai, im lặng còn hơn báo động giả
                if (mapping == null || mapping.Count == 0)
                {
                    return;
                }

                List<string> unknown = new List<string>();
                foreach (string name in settings.RulesByController.Keys)
                {
                    if (!mapping.ContainsKey(name))
                    {
                        unknown.Add(name);
                    }
                }

                if (unknown.Count > 0)
                {
                    LogSystem.Warn("MOS.API.GetFilterGuard: " + unknown.Count
                        + " ten controller khai trong App_Data\\GetFilterGuard.json KHONG ton tai => cac dong nay"
                        + " KHONG co tac dung: " + string.Join(", ", unknown.ToArray())
                        + ". Ten phai la ten class controller da BO hau to 'Controller'"
                        + " (HisSereServController => HisSereServ).");
                }
                else
                {
                    LogSystem.Info("MOS.API.GetFilterGuard: da doi chieu " + settings.RulesByController.Count
                        + " ten controller voi bang dinh tuyen Web API, khong co ten nao sai.");
                }
            }
            catch (Exception ex)
            {
                //Chỉ là bước đối chiếu để cảnh báo, hỏng thì bỏ qua chứ không được chặn việc nạp cấu hình
                LogSystem.Warn("MOS.API.GetFilterGuard: khong doi chieu duoc ten controller.", ex);
            }
        }

        private static bool ReadEnable()
        {
            string value = ConfigurationManager.AppSettings["MOS.API.GetFilterGuard.Enable"];
            if (string.IsNullOrWhiteSpace(value))
            {
                return true;
            }
            value = value.Trim();
            return value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

        private static int ReadReloadSeconds()
        {
            const int defaultSeconds = 60;
            string value = ConfigurationManager.AppSettings["MOS.API.GetFilterGuard.ReloadSeconds"];
            int parsed;
            if (!string.IsNullOrWhiteSpace(value) && int.TryParse(value.Trim(), out parsed) && parsed > 0)
            {
                return parsed;
            }
            return defaultSeconds;
        }
    }
}
