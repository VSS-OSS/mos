using Inventec.Common.Logging;
using MOS.MANAGER.Base.IntegrationError;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.VlgKdlyt
{
    /// <summary>
    /// Goi API Cong tiep nhan KDLYT Vinh Long theo tai lieu "API Document CongTiepNhan" V1.3 (21/07/2026):
    /// - POST /api/xac-thuc/token (application/json: {username, password})
    ///   => { success, code, message, data:{ access_token, token_type:"Bearer", expires_in, ma_don_vi } }
    /// - POST /api/kham-chua-benh/check-in (application/json + Authorization: Bearer)
    /// - POST /api/kham-chua-benh/bat-dau-kham (application/json + Authorization: Bearer)
    ///   => { success, code:"ACCEPTED"|"ACCEPTED_DUPLICATE", data:{ tracking_id, status:"QUEUED" } }
    ///
    /// Khac giao thuc cong CSDL 4750 cu (multipart get-token, {succeed, message}) nen KHONG tai su dung
    /// Csdl4750ApiClient duoc.
    ///
    /// Token cache theo chi nhanh, tu dang ky lai khi het han hoac bi tra ve 401.
    /// FAIL-FAST: dang nhap that bai voi loi KHONG TU HET (khong ket noi / 401 / 403 / 429) thi khoa
    /// viec goi cong cua chi nhanh do trong AUTH_FATAL_MINUTE phut — tranh tiep don lien tuc dam hang tram
    /// lan dang nhap sai lam cong KHOA tai khoan tich hop (403 ACCOUNT_LOCKED / 429 RATE_LIMITED).
    /// </summary>
    class VlgKdlytApiClient
    {
        private const int TIME_OUT_SECOND = 60;

        /// <summary>So giay tru truoc thoi diem het han de tranh dung token sap het han</summary>
        private const int EXPIRE_BUFFER_SECOND = 60;

        /// <summary>Han su dung token khi cong khong tra ve expires_in (tai lieu muc 2.1: 10800)</summary>
        private const int DEFAULT_EXPIRE_SECOND = 10800;

        private const int MIN_EXPIRE_SECOND = 60;

        /// <summary>Thoi gian khoa goi cong sau khi dang nhap that bai bang loi khong tu het</summary>
        private const int AUTH_FATAL_MINUTE = 5;

        private const int MAX_MESSAGE_LENGTH = 900;

        #region vCong 62522: phan loai nguon loi ghi vao cot VLG_*_DESC

        internal static readonly IntegrationPartner PARTNER = IntegrationPartner.HealthPortal("kho dữ liệu y tế Vĩnh Long");

        /// <summary>Do dai (byte) cot VLG_CHECKIN_DESC / VLG_EXAM_DESC (VARCHAR2(4000))</summary>
        internal const int DESC_MAX_BYTES = 4000;

        private const string HEADLINE_LOGIN = "Đăng nhập Cổng KDLYT Vĩnh Long thất bại";
        private const string HEADLINE_SEND = "Gửi dữ liệu lên Cổng KDLYT Vĩnh Long thất bại";

        /// <summary>Loi dang nhap (da phan loai) lam khoa goi cong theo chi nhanh, dung lai khi dang khoa</summary>
        private static readonly Dictionary<long, string> authFatalMessageByBranch = new Dictionary<long, string>();

        /// <summary>Thong bao da phan loai nguon loi -> ban rut gon (bo phan lien he, cat theo byte) de ghi cot mo ta loi</summary>
        private static VlgKdlytSyncResultADO FailBuilt(string message)
        {
            LogSystem.Warn("VLG KDLYT (vCong62522): " + message);
            return VlgKdlytSyncResultADO.Fail(IntegrationErrorMessage.ToShort(message, DESC_MAX_BYTES));
        }

        /// <summary>Chen cau nghiep vu vao sau nhan "[...] " cua thong bao da dung</summary>
        private static string InsertHeadline(string built, string headline)
        {
            if (string.IsNullOrWhiteSpace(built) || string.IsNullOrWhiteSpace(headline)) return built;
            int i = built.IndexOf("] ", StringComparison.Ordinal);
            if (i < 0 || !built.StartsWith("[")) return headline + ". " + built;
            return built.Substring(0, i + 2) + headline.Trim().TrimEnd('.') + ". " + built.Substring(i + 2);
        }

        #endregion

        private class TokenADO
        {
            public string Token { get; set; }
            public DateTime ExpireTime { get; set; }
        }

        private static readonly Dictionary<long, TokenADO> tokenByBranch = new Dictionary<long, TokenADO>();

        /// <summary>Thoi diem het khoa fail-fast theo chi nhanh</summary>
        private static readonly Dictionary<long, DateTime> authFatalUntilByBranch = new Dictionary<long, DateTime>();

        private static readonly object tokenLocker = new object();

        static VlgKdlytApiClient()
        {
            try
            {
                //.NET Framework 4.5 mac dinh chua bat TLS 1.2 -> cong Vinh Long HTTPS doi TLS >= 1.2
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>Gui du lieu json cua 1 su kien len cong</summary>
        public VlgKdlytSyncResultADO Send(long branchId, VlgKdlytConnectionADO connection, VlgKdlytEventType eventType, object data)
        {
            try
            {
                if (connection == null)
                {
                    return FailBuilt(IntegrationErrorMessage.ConfigError(PARTNER, "Chưa cấu hình thông tin kết nối Cổng KDLYT Vĩnh Long (MOS.HIS_KSK_SYNC.VLG_2062_CONNECTION_INFO)"));
                }

                string api = connection.GetApi(eventType);
                if (string.IsNullOrWhiteSpace(api))
                {
                    return FailBuilt(IntegrationErrorMessage.ConfigError(PARTNER, "Chưa xác định được đường dẫn API cho sự kiện " + eventType + " (kiểm tra TokenUrl trong MOS.HIS_KSK_SYNC.VLG_2062_CONNECTION_INFO)"));
                }

                string authFatalMessage = GetAuthFatalMessage(branchId);
                if (authFatalMessage != null)
                {
                    return FailBuilt(authFatalMessage);
                }

                string messageError = null;
                string token = this.GetToken(branchId, connection, false, ref messageError);
                if (string.IsNullOrWhiteSpace(token))
                {
                    return FailBuilt(!string.IsNullOrWhiteSpace(messageError) ? messageError : IntegrationErrorMessage.LoginError(PARTNER, "Lấy token Cổng KDLYT Vĩnh Long thất bại"));
                }

                bool unauthorized = false;
                VlgKdlytSyncResultADO result = this.Post(api, token, data, ref unauthorized);

                //Token co the bi cong huy truoc han => lay lai token moi va gui lai dung 1 lan
                if (unauthorized)
                {
                    LogSystem.Warn("VLG KDLYT: token bi tu choi (401), dang ky lai token va gui lai");
                    token = this.GetToken(branchId, connection, true, ref messageError);
                    if (string.IsNullOrWhiteSpace(token))
                    {
                        return FailBuilt(!string.IsNullOrWhiteSpace(messageError) ? messageError : IntegrationErrorMessage.LoginError(PARTNER, "Lấy lại token Cổng KDLYT Vĩnh Long thất bại"));
                    }
                    result = this.Post(api, token, data, ref unauthorized);
                }

                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return FailBuilt(IntegrationErrorMessage.FromException(ex, PARTNER, null, HEADLINE_SEND));
            }
        }

        private VlgKdlytSyncResultADO Post(string api, string token, object data, ref bool unauthorized)
        {
            unauthorized = false;
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(TIME_OUT_SECOND);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", "Bearer " + token);

                    string json = JsonConvert.SerializeObject(data);
                    HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");
                    LogSystem.Info(string.Format("VLG KDLYT: POST {0}. Data: {1}", api, json));

                    HttpResponseMessage response = client.PostAsync(api, content).Result;
                    string body = response.Content != null ? response.Content.ReadAsStringAsync().Result : null;
                    int status = (int)response.StatusCode;

                    LogSystem.Info(string.Format("VLG KDLYT: ket qua HTTP {0}. Body: {1}", status, Cut(body, 2000)));

                    if (response.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        unauthorized = true;
                        //vCong 62522: van 401 sau khi da lay lai token = tai khoan/quyen cau hinh tai vien
                        return FailBuilt(IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, api, status, response.ReasonPhrase, DescribeError(status, ParseObject(body), body)), PARTNER, null, HEADLINE_SEND));
                    }

                    JObject obj = ParseObject(body);

                    //Thanh cong = HTTP 200 + success = true. ACCEPTED_DUPLICATE (gui lai nguyen noi dung) cung la thanh cong.
                    if (response.IsSuccessStatusCode && IsSuccess(obj))
                    {
                        return VlgKdlytSyncResultADO.Ok(Truncate(BuildSuccessMessage(obj)));
                    }

                    //vCong 62522: HTTP loi -> phan loai theo ma HTTP (403 ORG_MISMATCH = cau hinh, 400 = du lieu/cong...);
                    //HTTP 2xx nhung success = false -> cong bao loi, giu nguyen van ma + mo ta cua cong
                    if (!response.IsSuccessStatusCode)
                    {
                        return FailBuilt(IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, api, status, response.ReasonPhrase, DescribeError(status, obj, body)), PARTNER, null, HEADLINE_SEND));
                    }
                    return FailBuilt(IntegrationErrorMessage.PartnerError(PARTNER, Truncate(DescribeError(status, obj, body)), HEADLINE_SEND));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return FailBuilt(IntegrationErrorMessage.FromException(IntegrationHttpError.WrapCall(ex, PARTNER, api), PARTNER, null, HEADLINE_SEND));
            }
        }

        #region Token

        /// <summary>Lay token tu cache theo chi nhanh, tu dang ky lai neu chua co / het han / bi yeu cau lam moi</summary>
        private string GetToken(long branchId, VlgKdlytConnectionADO connection, bool forceRefresh, ref string messageError)
        {
            lock (tokenLocker)
            {
                try
                {
                    if (!forceRefresh && tokenByBranch.ContainsKey(branchId))
                    {
                        TokenADO cached = tokenByBranch[branchId];
                        if (cached != null && !string.IsNullOrWhiteSpace(cached.Token) && DateTime.Now < cached.ExpireTime)
                        {
                            return cached.Token;
                        }
                    }

                    TokenADO token = this.RegisToken(branchId, connection, ref messageError);
                    if (token == null || string.IsNullOrWhiteSpace(token.Token))
                    {
                        tokenByBranch.Remove(branchId);
                        return null;
                    }

                    tokenByBranch[branchId] = token;
                    return token.Token;
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                    messageError = IntegrationErrorMessage.FromException(ex, PARTNER, null, HEADLINE_LOGIN);
                    return null;
                }
            }
        }

        /// <summary>POST /api/xac-thuc/token voi body JSON {username, password}</summary>
        private TokenADO RegisToken(long branchId, VlgKdlytConnectionADO connection, ref string messageError)
        {
            int status = 0;
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(TIME_OUT_SECOND);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    //KHONG log mat khau tich hop
                    string json = JsonConvert.SerializeObject(new { username = connection.Username, password = connection.Password });
                    HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = client.PostAsync(connection.TokenUrl, content).Result;
                    string body = response.Content != null ? response.Content.ReadAsStringAsync().Result : null;
                    status = (int)response.StatusCode;

                    JObject obj = ParseObject(body);
                    string accessToken = GetDataString(obj, "access_token");

                    if (!response.IsSuccessStatusCode || !IsSuccess(obj) || string.IsNullOrWhiteSpace(accessToken))
                    {
                        //vCong 62522: 5xx = phia cong; con lai (401 INVALID_CREDENTIALS, 403 ACCOUNT_LOCKED/MISSING_ORG_MAPPING,
                        //429, 2xx nhung success = false/khong co token) = tai khoan tich hop cau hinh tai vien
                        string describe = DescribeError(status, obj, body);
                        messageError = status >= 500
                            ? IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, connection.TokenUrl, status, response.ReasonPhrase, describe), PARTNER, null, HEADLINE_LOGIN)
                            : IntegrationErrorMessage.LoginError(PARTNER, describe);
                        LogSystem.Error("VLG KDLYT: " + messageError);
                        SetAuthFatalIfNeed(branchId, status, messageError);
                        return null;
                    }

                    //Ma don vi cua token phai khop MaDonVi cau hinh (= MA_CSKCB gui len), lech -> 403 ORG_MISMATCH moi ho so
                    string maDonViToken = GetDataString(obj, "ma_don_vi");
                    if (!string.IsNullOrWhiteSpace(maDonViToken)
                        && !string.Equals(maDonViToken.Trim(), connection.MaDonVi, StringComparison.OrdinalIgnoreCase))
                    {
                        LogSystem.Warn(string.Format(
                            "VLG KDLYT: ma_don_vi cua token ({0}) KHAC ma don vi cau hinh ({1}) -> cong se tra 403 ORG_MISMATCH."
                            + " Sua truong 1 cua MOS.HIS_KSK_SYNC.VLG_2062_CONNECTION_INFO cho khop tai khoan.",
                            maDonViToken, connection.MaDonVi));
                    }

                    TokenADO result = new TokenADO();
                    result.Token = accessToken;
                    result.ExpireTime = DateTime.Now.AddSeconds(GetExpireSecond(obj));
                    return result;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                messageError = IntegrationErrorMessage.FromException(IntegrationHttpError.WrapCall(ex, PARTNER, connection != null ? connection.TokenUrl : null), PARTNER, null, HEADLINE_LOGIN);
                //Khong ket noi duoc cung la loi khong tu het trong ngan han -> khoa tam de khong treo tung ho so
                SetAuthFatalIfNeed(branchId, 0, messageError);
                return null;
            }
        }

        /// <summary>expires_in la so GIAY hieu luc cua token (tai lieu muc 2.1)</summary>
        private static int GetExpireSecond(JObject obj)
        {
            try
            {
                string value = GetDataString(obj, "expires_in");
                int second = 0;
                if (int.TryParse(value, out second) && second > MIN_EXPIRE_SECOND)
                {
                    return second - EXPIRE_BUFFER_SECOND;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return DEFAULT_EXPIRE_SECOND - EXPIRE_BUFFER_SECOND;
        }

        #endregion

        #region Fail-fast dang nhap

        /// <summary>
        /// Cac loi dang nhap KHONG TU HET: khong ket noi (0), 401 INVALID_CREDENTIALS, 403 ACCOUNT_LOCKED /
        /// MISSING_ORG_MAPPING, 429 RATE_LIMITED. Loi 5xx co the tu het nen KHONG khoa.
        /// </summary>
        private static void SetAuthFatalIfNeed(long branchId, int status, string message)
        {
            if (status != 0 && status != 401 && status != 403 && status != 429)
            {
                return;
            }

            lock (tokenLocker)
            {
                authFatalUntilByBranch[branchId] = DateTime.Now.AddMinutes(AUTH_FATAL_MINUTE);
                authFatalMessageByBranch[branchId] = message;
            }
            LogSystem.Warn(string.Format(
                "VLG KDLYT: tam dung goi cong {0} phut cho chi nhanh {1} de tranh bi khoa tai khoan tich hop. Ly do: {2}",
                AUTH_FATAL_MINUTE, branchId, message));
        }

        /// <summary>Tra ve thong bao neu chi nhanh dang bi khoa goi cong, nguoc lai tra null</summary>
        private static string GetAuthFatalMessage(long branchId)
        {
            lock (tokenLocker)
            {
                if (!authFatalUntilByBranch.ContainsKey(branchId))
                {
                    return null;
                }

                DateTime until = authFatalUntilByBranch[branchId];
                if (DateTime.Now >= until)
                {
                    authFatalUntilByBranch.Remove(branchId);
                    authFatalMessageByBranch.Remove(branchId);
                    return null;
                }

                //vCong 62522: neu con giu loi dang nhap lan truoc (da phan loai: ket noi / tai khoan / phia cong) thi bao kem nguon loi do
                string headline = string.Format(
                    "Đang tạm dừng gọi cổng đến {0} do lần đăng nhập trước thất bại (kiểm tra tài khoản tích hợp trong MOS.HIS_KSK_SYNC.VLG_2062_CONNECTION_INFO)",
                    until.ToString("HH:mm:ss"));
                string last = authFatalMessageByBranch.ContainsKey(branchId) ? authFatalMessageByBranch[branchId] : null;
                return IntegrationErrorMessage.IsBuilt(last)
                    ? InsertHeadline(last, headline)
                    : IntegrationErrorMessage.ConfigError(PARTNER, headline);
            }
        }

        #endregion

        #region Doc response

        /// <summary>Envelope chung cua cong: { success, code, message, data, warnings, errors }</summary>
        private static bool IsSuccess(JObject obj)
        {
            try
            {
                if (obj == null) return false;
                JToken token = obj["success"];
                if (token == null || token.Type == JTokenType.Null) return false;
                if (token.Type == JTokenType.Boolean) return token.Value<bool>();
                bool value = false;
                return bool.TryParse(token.ToString(), out value) && value;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private static string BuildSuccessMessage(JObject obj)
        {
            try
            {
                string code = GetString(obj, "code");
                string trackingId = GetDataString(obj, "tracking_id");
                string status = GetDataString(obj, "status");

                StringBuilder sb = new StringBuilder();
                sb.Append(!string.IsNullOrWhiteSpace(code) ? code : "ACCEPTED");
                if (!string.IsNullOrWhiteSpace(status)) sb.Append(" - ").Append(status);
                if (!string.IsNullOrWhiteSpace(trackingId)) sb.Append(" - tracking_id: ").Append(trackingId);
                return sb.ToString();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return "ACCEPTED";
            }
        }

        /// <summary>Mo ta loi: "HTTP 403 ORG_MISMATCH - message; errors[]"</summary>
        private static string DescribeError(int status, JObject obj, string body)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("HTTP ").Append(status > 0 ? status.ToString() : "(khong ket noi duoc)");
            if (obj != null)
            {
                string code = GetString(obj, "code");
                string message = GetString(obj, "message");
                if (!string.IsNullOrWhiteSpace(code)) sb.Append(" ").Append(code);
                if (!string.IsNullOrWhiteSpace(message)) sb.Append(" - ").Append(message);

                string errors = FormatErrors(obj["errors"]);
                if (!string.IsNullOrWhiteSpace(errors)) sb.Append("; ").Append(errors);
            }
            else if (!string.IsNullOrWhiteSpace(body))
            {
                sb.Append(" - ").Append(Cut(body, 300));
            }
            return sb.ToString();
        }

        private static string FormatErrors(JToken errors)
        {
            try
            {
                JArray arr = errors as JArray;
                if (arr == null || arr.Count == 0) return null;

                List<string> parts = new List<string>();
                foreach (JToken item in arr)
                {
                    if (parts.Count >= 3)
                    {
                        parts.Add("...");
                        break;
                    }

                    JObject itemObj = item as JObject;
                    if (itemObj != null)
                    {
                        string code = (string)itemObj["code"];
                        string message = (string)itemObj["message"];
                        parts.Add((code ?? "") + (string.IsNullOrWhiteSpace(message) ? "" : (": " + message)));
                    }
                    else
                    {
                        parts.Add(item.ToString());
                    }
                }
                return string.Join(" | ", parts);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        private static JObject ParseObject(string body)
        {
            if (string.IsNullOrWhiteSpace(body)) return null;
            try
            {
                JToken root = JToken.Parse(body);
                if (root == null || root.Type != JTokenType.Object) return null;
                return (JObject)root;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static string GetString(JObject obj, string name)
        {
            if (obj == null) return null;
            JToken token = obj[name];
            return (token != null && token.Type != JTokenType.Null) ? token.ToString() : null;
        }

        private static string GetDataString(JObject obj, string name)
        {
            if (obj == null) return null;
            JObject data = obj["data"] as JObject;
            return GetString(data, name);
        }

        #endregion

        internal static string Truncate(string message)
        {
            if (string.IsNullOrEmpty(message)) return message;
            return message.Length > MAX_MESSAGE_LENGTH ? message.Substring(0, MAX_MESSAGE_LENGTH) : message;
        }

        private static string Cut(string value, int max)
        {
            if (string.IsNullOrEmpty(value)) return "(rong)";
            return value.Length <= max ? value : value.Substring(0, max) + "...";
        }
    }
}
