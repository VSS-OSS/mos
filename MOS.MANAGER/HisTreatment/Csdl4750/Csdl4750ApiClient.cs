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

namespace MOS.MANAGER.HisTreatment.Csdl4750
{
    /// <summary>
    /// Lop goi API cong CSDL 4750 theo tai lieu "API KCB Document 4750 v2":
    /// - POST get-token (multipart/form-data: username, password) => { success, message, type, time, token }
    ///   trong do time la so PHUT hieu luc cua token
    /// - POST csdl-4750/dong-bo-check-in-kcb (application/json) => { succeed, message }
    /// - POST csdl-4750/dong-bo-bat-dau-kham-kcb (application/json) => { succeed, message }
    /// - POST csdl-4750/import-csdl-4750-by-xml-file (multipart/form-data: file_xml = noi dung xml base64)
    ///   => { TotalSucceed, Inserted, Updated, TotalFailed, ListFailed, Total }
    /// Token duoc cache theo chi nhanh va tu dang ky lai khi het han hoac bi tra ve 401
    /// </summary>
    class Csdl4750ApiClient
    {
        private const int TIME_OUT_SECOND = 120;

        /// <summary>
        /// So giay tru truoc thoi diem het han de tranh dung token sap het han
        /// </summary>
        private const int EXPIRE_BUFFER_SECOND = 60;

        /// <summary>
        /// Han su dung token khi cong khong tra ve truong time
        /// </summary>
        private const int DEFAULT_EXPIRE_SECOND = 3600;

        private const int MAX_MESSAGE_LENGTH = 900;

        #region vCong 62522: phan loai nguon loi ghi vao cot CSDL4750_*_DESC

        internal static readonly IntegrationPartner PARTNER = IntegrationPartner.HealthPortal("CSDL 4750 (Bộ Y tế)");

        /// <summary>Do dai (byte) cot CSDL4750_CHECKIN_DESC / CSDL4750_EXAM_DESC (VARCHAR2(4000))</summary>
        internal const int DESC_MAX_BYTES = 4000;

        private const string HEADLINE_LOGIN = "Đăng nhập CSDL 4750 thất bại";
        private const string HEADLINE_SEND = "Gửi dữ liệu lên CSDL 4750 thất bại";

        /// <summary>Thong bao da phan loai nguon loi -> ban rut gon (bo phan lien he, cat theo byte) de ghi cot mo ta loi</summary>
        private static Csdl4750SyncResultADO FailBuilt(string message)
        {
            LogSystem.Warn("CSDL 4750 (vCong62522): " + message);
            return Csdl4750SyncResultADO.Fail(IntegrationErrorMessage.ToShort(message, DESC_MAX_BYTES));
        }

        private static string BuildUrl(string address, string api)
        {
            try
            {
                return GetBaseAddress(address) + GetRelativeApi(api ?? "");
            }
            catch (Exception)
            {
                return api;
            }
        }

        #endregion

        private class TokenADO
        {
            public string Token { get; set; }
            public DateTime ExpireTime { get; set; }
        }

        private static readonly Dictionary<long, TokenADO> tokenByBranch = new Dictionary<long, TokenADO>();
        private static readonly object tokenLocker = new object();

        static Csdl4750ApiClient()
        {
            try
            {
                //.NET Framework 4.5 mac dinh chua bat TLS 1.2 -> bo sung de tranh loi "Could not create SSL/TLS secure channel"
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Gui du lieu json len cong (su kien check-in / bat dau kham)
        /// </summary>
        public Csdl4750SyncResultADO Send(long branchId, Csdl4750ConnectionADO connection, Csdl4750EventType eventType, object data)
        {
            return this.Execute(branchId, connection, eventType, data);
        }

        private Csdl4750SyncResultADO Execute(long branchId, Csdl4750ConnectionADO connection, Csdl4750EventType eventType, object jsonData)
        {
            try
            {
                if (connection == null)
                {
                    return FailBuilt(IntegrationErrorMessage.ConfigError(PARTNER, "Chưa cấu hình thông tin kết nối CSDL 4750 (HIS.CSDL_4750.CONNECTION_INFO)"));
                }

                string api = connection.GetApi(eventType);
                if (string.IsNullOrWhiteSpace(api))
                {
                    return FailBuilt(IntegrationErrorMessage.ConfigError(PARTNER, string.Format("Chưa cấu hình đường dẫn API cho sự kiện {0} trong HIS.CSDL_4750.CONNECTION_INFO", eventType)));
                }

                string messageError = null;
                string token = this.GetToken(branchId, connection, false, ref messageError);
                if (string.IsNullOrWhiteSpace(token))
                {
                    return FailBuilt(!string.IsNullOrWhiteSpace(messageError) ? messageError : IntegrationErrorMessage.LoginError(PARTNER, "Lấy token CSDL 4750 thất bại"));
                }

                bool unauthorized = false;
                Csdl4750SyncResultADO result = this.Post(connection, api, token, jsonData, ref unauthorized);

                //Token co the bi cong huy truoc han => lay lai token moi va gui lai dung 1 lan
                if (unauthorized)
                {
                    LogSystem.Warn("CSDL 4750: token bi tu choi (401), dang ky lai token va gui lai");
                    token = this.GetToken(branchId, connection, true, ref messageError);
                    if (string.IsNullOrWhiteSpace(token))
                    {
                        return FailBuilt(!string.IsNullOrWhiteSpace(messageError) ? messageError : IntegrationErrorMessage.LoginError(PARTNER, "Lấy lại token CSDL 4750 thất bại"));
                    }
                    result = this.Post(connection, api, token, jsonData, ref unauthorized);
                }

                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return FailBuilt(IntegrationErrorMessage.FromException(ex, PARTNER, null, HEADLINE_SEND));
            }
        }

        private Csdl4750SyncResultADO Post(Csdl4750ConnectionADO connection, string api, string token, object jsonData, ref bool unauthorized)
        {
            unauthorized = false;
            string url = BuildUrl(connection != null ? connection.Address : null, api);
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(GetBaseAddress(connection.Address));
                    client.Timeout = TimeSpan.FromSeconds(TIME_OUT_SECOND);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", "bearer " + token);

                    string json = JsonConvert.SerializeObject(jsonData);
                    HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");
                    LogSystem.Info(string.Format("CSDL 4750: POST {0}{1}. Data: {2}", client.BaseAddress, GetRelativeApi(api), json));

                    HttpResponseMessage response = client.PostAsync(GetRelativeApi(api), content).Result;
                    string body = response.Content != null ? response.Content.ReadAsStringAsync().Result : null;

                    LogSystem.Info(string.Format("CSDL 4750: ket qua {0}. Body: {1}", response.StatusCode, body));

                    if (response.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        unauthorized = true;
                        //vCong 62522: 401 sau khi da lay lai token = tai khoan/quyen cau hinh tai vien
                        return FailBuilt(IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, url, (int)response.StatusCode, response.ReasonPhrase, body), PARTNER, null, HEADLINE_SEND));
                    }

                    if (!response.IsSuccessStatusCode)
                    {
                        return FailBuilt(IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, url, (int)response.StatusCode, response.ReasonPhrase, body), PARTNER, null, HEADLINE_SEND));
                    }

                    return ParseResult(body);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return FailBuilt(IntegrationErrorMessage.FromException(IntegrationHttpError.WrapCall(ex, PARTNER, url), PARTNER, null, HEADLINE_SEND));
            }
        }

        /// <summary>
        /// Doc ket qua { succeed, message } cua su kien check-in / bat dau kham.
        /// Chi coi la that bai khi cong bao loi tuong minh
        /// </summary>
        private static Csdl4750SyncResultADO ParseResult(string body)
        {
            try
            {
                JObject obj = ParseObject(body);
                if (obj == null)
                {
                    return Csdl4750SyncResultADO.Ok();
                }

                JToken successToken = obj["succeed"] ?? obj["success"] ?? obj["Succeed"] ?? obj["Success"] ?? obj["isSuccess"];
                if (successToken != null && successToken.Type != JTokenType.Null)
                {
                    bool succeed = false;
                    if (successToken.Type == JTokenType.Boolean)
                    {
                        succeed = successToken.Value<bool>();
                    }
                    else if (!bool.TryParse(successToken.ToString(), out succeed))
                    {
                        succeed = IsSuccessCode(successToken.ToString());
                    }

                    if (!succeed)
                    {
                        //vCong 62522: cong nhan yeu cau nhung bao that bai -> loi/du lieu phia cong, giu nguyen van mo ta cua cong
                        return FailBuilt(IntegrationErrorMessage.PartnerError(PARTNER, GetMessage(obj, body), HEADLINE_SEND));
                    }
                    return Csdl4750SyncResultADO.Ok();
                }

                return Csdl4750SyncResultADO.Ok();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return Csdl4750SyncResultADO.Ok();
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

        private static bool IsSuccessCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return true;
            string value = code.Trim();
            return value == "1" || value == "0" || value == "00" || value == "000" || value == "200" || value == "201"
                || value.Equals("OK", StringComparison.OrdinalIgnoreCase)
                || value.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

        private static string GetMessage(JObject obj, string body)
        {
            JToken messageToken = obj["message"] ?? obj["Message"] ?? obj["moTa"] ?? obj["error"];
            if (messageToken != null && messageToken.Type != JTokenType.Null)
            {
                return messageToken.ToString();
            }
            return body;
        }

        /// <summary>
        /// Lay token tu cache theo chi nhanh, tu dang ky lai neu chua co/het han/bi yeu cau lam moi
        /// </summary>
        private string GetToken(long branchId, Csdl4750ConnectionADO connection, bool forceRefresh, ref string messageError)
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

                    TokenADO token = this.RegisToken(connection, ref messageError);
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

        /// <summary>
        /// Dang ky phien lam viec: POST get-token voi multipart/form-data username|password
        /// </summary>
        private TokenADO RegisToken(Csdl4750ConnectionADO connection, ref string messageError)
        {
            string url = BuildUrl(connection != null ? connection.Address : null, connection != null ? connection.LoginApi : null);
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(GetBaseAddress(connection.Address));
                    client.Timeout = TimeSpan.FromSeconds(TIME_OUT_SECOND);
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    MultipartFormDataContent form = new MultipartFormDataContent();
                    form.Add(new StringContent(connection.Username, Encoding.UTF8), "username");
                    form.Add(new StringContent(connection.Password, Encoding.UTF8), "password");

                    HttpResponseMessage response = client.PostAsync(GetRelativeApi(connection.LoginApi), form).Result;
                    string body = response.Content != null ? response.Content.ReadAsStringAsync().Result : null;

                    if (!response.IsSuccessStatusCode)
                    {
                        //vCong 62522: 401/403 = tai khoan cau hinh tai vien, 5xx = phia cong
                        messageError = IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, url, (int)response.StatusCode, response.ReasonPhrase, body), PARTNER, null, HEADLINE_LOGIN);
                        LogSystem.Warn(messageError);
                        return null;
                    }

                    return ParseToken(body, ref messageError);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                messageError = IntegrationErrorMessage.FromException(IntegrationHttpError.WrapCall(ex, PARTNER, url), PARTNER, null, HEADLINE_LOGIN);
                return null;
            }
        }

        private static TokenADO ParseToken(string body, ref string messageError)
        {
            try
            {
                JObject obj = ParseObject(body);
                if (obj == null)
                {
                    messageError = IntegrationErrorMessage.Build(ErrorSource.Partner, PARTNER, HEADLINE_LOGIN + ": phản hồi đăng nhập không đúng định dạng", body);
                    return null;
                }

                //Mot so cong tra token trong nut con
                JObject holder = obj;
                if (holder["token"] == null && holder["access_token"] == null)
                {
                    foreach (string child in new string[] { "data", "result" })
                    {
                        JToken childToken = obj[child];
                        if (childToken != null && childToken.Type == JTokenType.Object)
                        {
                            holder = (JObject)childToken;
                            break;
                        }
                    }
                }

                JToken tokenValue = holder["token"] ?? holder["access_token"] ?? holder["accessToken"];
                if (tokenValue == null || tokenValue.Type == JTokenType.Null || string.IsNullOrWhiteSpace(tokenValue.ToString()))
                {
                    //vCong 62522: cong tra ve khong co token (thuong kem message sai tai khoan/mat khau)
                    messageError = IntegrationErrorMessage.LoginError(PARTNER, "Không có token trong phản hồi: " + GetMessage(obj, body));
                    return null;
                }

                TokenADO result = new TokenADO();
                result.Token = tokenValue.ToString();
                result.ExpireTime = DateTime.Now.AddSeconds(GetExpireSecond(holder) - EXPIRE_BUFFER_SECOND);
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                messageError = IntegrationErrorMessage.FromException(ex, PARTNER, null, HEADLINE_LOGIN);
                return null;
            }
        }

        /// <summary>
        /// Truong time cua cong la so PHUT hieu luc cua token
        /// </summary>
        private static int GetExpireSecond(JObject holder)
        {
            try
            {
                JToken minuteToken = holder["time"] ?? holder["Time"];
                if (minuteToken != null && minuteToken.Type != JTokenType.Null)
                {
                    int minute = 0;
                    if (int.TryParse(minuteToken.ToString(), out minute) && minute > 0)
                    {
                        return minute * 60;
                    }
                }

                JToken secondToken = holder["expires_in"] ?? holder["expiresIn"];
                if (secondToken != null && secondToken.Type != JTokenType.Null)
                {
                    int second = 0;
                    if (int.TryParse(secondToken.ToString(), out second) && second > EXPIRE_BUFFER_SECOND)
                    {
                        return second;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return DEFAULT_EXPIRE_SECOND;
        }

        private static string GetBaseAddress(string address)
        {
            string result = address.Trim();
            if (!result.EndsWith("/"))
            {
                result = result + "/";
            }
            return result;
        }

        private static string GetRelativeApi(string api)
        {
            string result = api.Trim();
            while (result.StartsWith("/"))
            {
                result = result.Substring(1);
            }
            return result;
        }

        internal static string Truncate(string message)
        {
            if (string.IsNullOrEmpty(message)) return message;
            return message.Length > MAX_MESSAGE_LENGTH ? message.Substring(0, MAX_MESSAGE_LENGTH) : message;
        }
    }
}
