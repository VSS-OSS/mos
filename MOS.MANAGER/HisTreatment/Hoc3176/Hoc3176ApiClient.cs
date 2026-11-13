using Inventec.Common.Logging;
using MOS.MANAGER.Base.IntegrationError;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;

namespace MOS.MANAGER.HisTreatment.Hoc3176
{
    /// <summary>
    /// Tang gui ban tin len Trung tam dieu hanh y te (cong du lieu y te) theo QD 3176.
    ///
    /// Duong gui CO DINH trong ma nguon (giong Frontend): truong PushUrl cua khoa cau hinh la duong
    /// gui cua lien thong Kham suc khoe, KHONG dung cho Kham chua benh. Doi moi truong thu/that ->
    /// sua hang RECEIVER_BASE roi build lai.
    ///
    /// Xac thuc Keycloak: POST {TokenUrl} dang application/x-www-form-urlencoded
    /// (client_id, username, password, grant_type) -> access_token + expires_in (giay).
    /// Than ban tin: XML nguyen ban (application/xml) + header 'tinh' / 'csyt'.
    /// Cong tra: { code:200, message:"success", result:"{ma giao dich}" }.
    ///
    /// KHONG log mat khau, KHONG log than ban tin (chua ten/giay to/chan doan benh nhan).
    /// </summary>
    class Hoc3176ApiClient
    {
        private const string RECEIVER_BASE = "https://mocapi.congdulieuyte.vn/hoc-receiver/api/receiver";
        private const string PATH_CHECKIN = "hoc-130-ck/checkin";

        private const int SUCCESS_CODE = 200;
        private const string SUCCESS_MESSAGE = "success";

        private const int TIME_OUT_SECOND = 60;

        /// <summary>Tru hao truoc khi token het han de khong gui bang token sap chet</summary>
        private const int EXPIRE_BUFFER_SECOND = 60;

        /// <summary>Cong khong tra expires_in -> gioi han cache 15 phut (bang tran cua lien thong KSK cung cong)</summary>
        private const int DEFAULT_EXPIRE_SECOND = 900;
        private const int MIN_EXPIRE_SECOND = 60;

        /// <summary>Sai tai khoan / bi chan -> ngung dap cong trong 5 phut, tranh bi rate-limit</summary>
        private const int AUTH_FATAL_MINUTE = 5;

        private const int MAX_MESSAGE_LENGTH = 900;

        #region vCong 62522: phan loai nguon loi ghi vao cot HOC_CHECKIN_DESC

        internal static readonly IntegrationPartner PARTNER = IntegrationPartner.HealthPortal("cổng HOC - Trung tâm điều hành y tế");

        /// <summary>Do dai (byte) cot HOC_CHECKIN_DESC (VARCHAR2(2000))</summary>
        internal const int DESC_MAX_BYTES = 2000;

        private const string HEADLINE_LOGIN = "Đăng nhập cổng HOC (Trung tâm điều hành y tế) thất bại";
        internal const string HEADLINE_SEND = "Gửi bản tin check-in lên cổng HOC (Trung tâm điều hành y tế) thất bại";

        /// <summary>Thong bao da phan loai nguon loi -> ban rut gon (bo phan lien he, cat theo byte) de ghi cot mo ta loi</summary>
        private static Hoc3176SyncResultADO FailBuilt(string message)
        {
            LogSystem.Warn("HOC 3176 (vCong62522): " + message);
            return Hoc3176SyncResultADO.Fail(IntegrationErrorMessage.ToShort(message, DESC_MAX_BYTES));
        }

        #endregion

        private class TokenADO
        {
            public string Token { get; set; }
            public DateTime ExpireTime { get; set; }
        }

        private static readonly Dictionary<long, TokenADO> tokenByBranch = new Dictionary<long, TokenADO>();
        private static readonly Dictionary<long, DateTime> authFatalUntilByBranch = new Dictionary<long, DateTime>();
        private static readonly object tokenLocker = new object();

        static Hoc3176ApiClient()
        {
            try
            {
                //.NET Framework 4.5 mac dinh chua bat TLS 1.2 -> cong HTTPS doi TLS >= 1.2
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>Gui ban tin trang thai KCB (check-in) cua mot ho so</summary>
        public Hoc3176SyncResultADO SendCheckIn(long branchId, Hoc3176ConnectionADO connection, byte[] xmlBytes, string treatmentCode)
        {
            try
            {
                if (connection == null)
                {
                    return FailBuilt(IntegrationErrorMessage.ConfigError(PARTNER, "Chưa cấu hình thông tin kết nối Trung tâm điều hành y tế (MOS.HIS_KSK_SYNC.HSSK_HOC_2062_CONNECTION_INFO)"));
                }

                if (xmlBytes == null || xmlBytes.Length == 0)
                {
                    return FailBuilt(IntegrationErrorMessage.BusinessError(PARTNER, "Không có dữ liệu XML check-in để gửi"));
                }

                string authFatalMessage = GetAuthFatalMessage(branchId);
                if (authFatalMessage != null)
                {
                    return FailBuilt(IntegrationErrorMessage.ConfigError(PARTNER, authFatalMessage));
                }

                string messageError = null;
                string token = this.GetToken(branchId, connection, false, ref messageError);
                if (string.IsNullOrWhiteSpace(token))
                {
                    return FailBuilt(!string.IsNullOrWhiteSpace(messageError) ? messageError : IntegrationErrorMessage.LoginError(PARTNER, "Lấy token Trung tâm điều hành y tế thất bại"));
                }

                bool unauthorized = false;
                Hoc3176SyncResultADO result = this.Post(connection, token, xmlBytes, treatmentCode, ref unauthorized);

                //Token co the bi cong huy truoc han -> lay lai token moi va gui lai dung 1 lan
                if (unauthorized)
                {
                    LogSystem.Warn("HOC 3176: token bi tu choi (401), dang ky lai token va gui lai. Ma dieu tri: " + treatmentCode);
                    token = this.GetToken(branchId, connection, true, ref messageError);
                    if (string.IsNullOrWhiteSpace(token))
                    {
                        return FailBuilt(!string.IsNullOrWhiteSpace(messageError) ? messageError : IntegrationErrorMessage.LoginError(PARTNER, "Lấy lại token Trung tâm điều hành y tế thất bại"));
                    }
                    result = this.Post(connection, token, xmlBytes, treatmentCode, ref unauthorized);
                }

                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return FailBuilt(IntegrationErrorMessage.FromException(ex, PARTNER, null, HEADLINE_SEND));
            }
        }

        private Hoc3176SyncResultADO Post(Hoc3176ConnectionADO connection, string token, byte[] xmlBytes, string treatmentCode, ref bool unauthorized)
        {
            unauthorized = false;
            try
            {
                string url = RECEIVER_BASE.TrimEnd('/') + "/" + PATH_CHECKIN;

                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(TIME_OUT_SECOND);

                    using (ByteArrayContent content = new ByteArrayContent(xmlBytes))
                    {
                        content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/xml");

                        using (HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, url))
                        {
                            request.Content = content;
                            request.Headers.TryAddWithoutValidation("Authorization", "Bearer " + token);
                            request.Headers.TryAddWithoutValidation("tinh", connection.MaTinh ?? "");
                            request.Headers.TryAddWithoutValidation("csyt", connection.MaCsytHeader ?? "");

                            HttpResponseMessage response = client.SendAsync(request).Result;
                            string body = response.Content != null ? response.Content.ReadAsStringAsync().Result : "";
                            int status = (int)response.StatusCode;

                            if (status == 401 || status == 403)
                            {
                                unauthorized = true;
                                //vCong 62522: van bi tu choi sau khi lay lai token = tai khoan/quyen cau hinh tai vien
                                return FailBuilt(IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, url, status, response.ReasonPhrase, body), PARTNER, null, HEADLINE_SEND));
                            }

                            JObject obj = ParseJson(body);
                            bool success = IsSuccess(obj);

                            //KHONG log than ban tin (chua thong tin benh nhan) - chi log ma dieu tri va ket qua
                            LogSystem.Info(string.Format("HOC 3176: [KET QUA] Check-in. Ma dieu tri: {0}; HTTP {1}; code={2}; result={3}; message={4}",
                                treatmentCode, status, GetValue(obj, "code"), GetValue(obj, "result"), GetValue(obj, "message")));

                            if (success)
                            {
                                return Hoc3176SyncResultADO.Ok("HOC: da tiep nhan", GetValue(obj, "result"));
                            }

                            //vCong 62522: HTTP loi -> phan loai theo ma HTTP; HTTP 2xx nhung code/message khac success -> cong bao loi, giu nguyen van
                            if (status < 200 || status >= 300)
                            {
                                return FailBuilt(IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, url, status, response.ReasonPhrase, body), PARTNER, null, HEADLINE_SEND));
                            }
                            return FailBuilt(IntegrationErrorMessage.PartnerError(PARTNER, Truncate(DescribeError(status, obj, body)), HEADLINE_SEND));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error("HOC 3176: gui check-in that bai. Ma dieu tri: " + treatmentCode, ex);
                return FailBuilt(IntegrationErrorMessage.FromException(IntegrationHttpError.WrapCall(ex, PARTNER, RECEIVER_BASE.TrimEnd('/') + "/" + PATH_CHECKIN), PARTNER, null, HEADLINE_SEND));
            }
        }

        private string GetToken(long branchId, Hoc3176ConnectionADO connection, bool forceRefresh, ref string messageError)
        {
            try
            {
                lock (tokenLocker)
                {
                    if (!forceRefresh && tokenByBranch.ContainsKey(branchId))
                    {
                        TokenADO cached = tokenByBranch[branchId];
                        if (cached != null && !string.IsNullOrWhiteSpace(cached.Token) && cached.ExpireTime > DateTime.Now)
                        {
                            return cached.Token;
                        }
                    }

                    TokenADO tokenADO = this.RegisToken(branchId, connection, ref messageError);
                    if (tokenADO == null) return null;

                    tokenByBranch[branchId] = tokenADO;
                    return tokenADO.Token;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                messageError = IntegrationErrorMessage.FromException(ex, PARTNER, null, HEADLINE_LOGIN);
                return null;
            }
        }

        private TokenADO RegisToken(long branchId, Hoc3176ConnectionADO connection, ref string messageError)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(TIME_OUT_SECOND);

                    List<KeyValuePair<string, string>> form = new List<KeyValuePair<string, string>>();
                    form.Add(new KeyValuePair<string, string>("client_id", connection.ClientId ?? ""));
                    form.Add(new KeyValuePair<string, string>("username", connection.Username ?? ""));
                    form.Add(new KeyValuePair<string, string>("password", connection.Password ?? ""));
                    form.Add(new KeyValuePair<string, string>("grant_type", connection.GrantType ?? ""));

                    //KHONG log mat khau
                    LogSystem.Info(string.Format("HOC 3176: dang nhap {0}; client_id={1}; username={2}; grant_type={3}",
                        connection.TokenUrl, connection.ClientId, connection.Username, connection.GrantType));

                    using (FormUrlEncodedContent content = new FormUrlEncodedContent(form))
                    {
                        HttpResponseMessage response = client.PostAsync(connection.TokenUrl, content).Result;
                        string body = response.Content != null ? response.Content.ReadAsStringAsync().Result : "";
                        int status = (int)response.StatusCode;

                        if (!response.IsSuccessStatusCode)
                        {
                            SetAuthFatalIfNeed(branchId, status);
                            //vCong 62522: 400/401/403 (invalid_grant, sai tai khoan) = cau hinh tai vien, 5xx = phia cong. Than phan hoi khong chua mat khau
                            messageError = (status == 400 || status == 401 || status == 403)
                                ? IntegrationErrorMessage.LoginError(PARTNER, "HTTP " + status + (string.IsNullOrWhiteSpace(body) ? "" : ": " + body))
                                : IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, connection.TokenUrl, status, response.ReasonPhrase, body), PARTNER, null, HEADLINE_LOGIN);
                            LogSystem.Warn("HOC 3176: dang nhap that bai. HTTP " + status);
                            return null;
                        }

                        JObject obj = ParseJson(body);
                        string token = GetValue(obj, "access_token");
                        if (string.IsNullOrWhiteSpace(token))
                        {
                            messageError = IntegrationErrorMessage.LoginError(PARTNER, "Cổng không trả về access_token");
                            LogSystem.Warn("HOC 3176: cong khong tra ve access_token");
                            return null;
                        }

                        TokenADO result = new TokenADO();
                        result.Token = token;
                        result.ExpireTime = DateTime.Now.AddSeconds(GetExpireSecond(obj) - EXPIRE_BUFFER_SECOND);

                        LogSystem.Info("HOC 3176: dang nhap thanh cong. Token het han: " + result.ExpireTime.ToString("dd/MM/yyyy HH:mm:ss"));
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                messageError = IntegrationErrorMessage.FromException(IntegrationHttpError.WrapCall(ex, PARTNER, connection != null ? connection.TokenUrl : null), PARTNER, null, HEADLINE_LOGIN);
                return null;
            }
        }

        private static int GetExpireSecond(JObject obj)
        {
            try
            {
                string value = GetValue(obj, "expires_in");
                int second = 0;
                if (!string.IsNullOrWhiteSpace(value) && int.TryParse(value, out second) && second > MIN_EXPIRE_SECOND)
                {
                    //Khong cache qua tran 15 phut du cong tra expires_in lon hon
                    return second < DEFAULT_EXPIRE_SECOND ? second : DEFAULT_EXPIRE_SECOND;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
            return DEFAULT_EXPIRE_SECOND;
        }

        private static void SetAuthFatalIfNeed(long branchId, int status)
        {
            try
            {
                if (status == 400 || status == 401 || status == 403 || status == 429)
                {
                    lock (tokenLocker)
                    {
                        authFatalUntilByBranch[branchId] = DateTime.Now.AddMinutes(AUTH_FATAL_MINUTE);
                    }
                    LogSystem.Warn(string.Format("HOC 3176: dang nhap loi HTTP {0} -> tam ngung day len cong {1} phut", status, AUTH_FATAL_MINUTE));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private static string GetAuthFatalMessage(long branchId)
        {
            try
            {
                lock (tokenLocker)
                {
                    if (authFatalUntilByBranch.ContainsKey(branchId))
                    {
                        DateTime until = authFatalUntilByBranch[branchId];
                        if (until > DateTime.Now)
                        {
                            return string.Format("Tạm ngừng đẩy lên cổng đến {0} do lần đăng nhập trước bị từ chối: kiểm tra lại tài khoản trong khóa cấu hình MOS.HIS_KSK_SYNC.HSSK_HOC_2062_CONNECTION_INFO",
                                until.ToString("HH:mm:ss"));
                        }
                        authFatalUntilByBranch.Remove(branchId);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
            return null;
        }

        private static bool IsSuccess(JObject obj)
        {
            try
            {
                if (obj == null) return false;
                string code = GetValue(obj, "code");
                string message = GetValue(obj, "message");
                int codeValue = 0;
                bool codeOk = !string.IsNullOrWhiteSpace(code) && int.TryParse(code, out codeValue) && codeValue == SUCCESS_CODE;
                bool messageOk = !string.IsNullOrWhiteSpace(message) && message.Trim().ToLower() == SUCCESS_MESSAGE;
                return codeOk && messageOk;
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return false;
            }
        }

        private static string DescribeError(int status, JObject obj, string body)
        {
            try
            {
                string message = GetValue(obj, "message");
                if (!string.IsNullOrWhiteSpace(message))
                {
                    return "HTTP " + status + " - " + message;
                }
                return "HTTP " + status + (string.IsNullOrWhiteSpace(body) ? "" : " - " + body);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                return "HTTP " + status;
            }
        }

        private static JObject ParseJson(string body)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(body)) return null;
                return JObject.Parse(body);
            }
            catch (Exception)
            {
                //Cong tra ve khong phai JSON (trang loi HTML, chuoi thuong) -> khong coi la loi he thong
                return null;
            }
        }

        private static string GetValue(JObject obj, string name)
        {
            try
            {
                if (obj == null) return null;
                JToken token = obj[name];
                return token != null ? token.ToString() : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static string Truncate(string message)
        {
            if (string.IsNullOrEmpty(message)) return "";
            message = message.Trim();
            return message.Length <= MAX_MESSAGE_LENGTH ? message : message.Substring(0, MAX_MESSAGE_LENGTH);
        }
    }
}
