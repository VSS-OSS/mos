using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Napas;
using MOS.TDO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.CheckQrStatus
{
    public class NapasLoginResult
    {
        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("expires_in")]
        public string ExpiresIn { get; set; }

        public bool IsSuccess
        {
            get { return !string.IsNullOrEmpty(AccessToken) && !string.IsNullOrWhiteSpace(TokenType); }
        }

        public DateTime? ExpireTime
        {
            get
            {
                int seconds;
                if (int.TryParse(ExpiresIn, out seconds))
                {
                    return DateTime.UtcNow.AddSeconds(seconds);
                }
                return null;
            }
        }

        public bool IsExpired
        {
            get
            {
                if (ExpireTime.HasValue)
                {
                    return DateTime.UtcNow >= ExpireTime.Value;
                }
                return true;
            }
        }
    }
    public class NapasApiService
    {
        internal static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("NAPAS");

        /// <summary>
        /// vCong 62522: lỗi (đã gắn nguồn lỗi) của lần gọi NAPAS gần nhất trên đối tượng này, null nếu thành công.
        /// Lớp này không có CommonParam nên nơi gọi lấy lỗi ở đây để báo cho người dùng.
        /// </summary>
        public Exception LastError { get; private set; }

        public NapasLoginResult NapasLogin()
        {
            this.LastError = null;
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Ssl3;
                Inventec.Common.Logging.LogSystem.Info(string.Format("[NapasLogin][Step 1] TLS protocols enabled: {0}", ServicePointManager.SecurityProtocol));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(string.Format("[NapasLogin][Step 1] Failed to set TLS protocol: {0}", ex));
                this.LastError = ex;
                return null;
            }
            string baseUri = null, certPassword = null, privatekey = null, pfxPath = null;
            try
            {
                baseUri = ConfigurationManager.AppSettings["MOS.MANAGER.NAPAS.BaseURI"];
                pfxPath = ConfigurationManager.AppSettings["MOS.MANAGER.NAPAS.PfxPath"];
                certPassword = ConfigurationManager.AppSettings["MOS.MANAGER.NAPAS.PrivateCertPass"];
                privatekey = ConfigurationManager.AppSettings["MOS.MANAGER.NAPAS.PrivateKeyPath"];
                Inventec.Common.Logging.LogSystem.Debug(string.Format("[NapasLogin][Step 2] Config loaded - BaseURI: {0}, pfxPath: {1}", baseUri, pfxPath));

                if (string.IsNullOrWhiteSpace(baseUri) || string.IsNullOrWhiteSpace(pfxPath))
                {
                    Inventec.Common.Logging.LogSystem.Error("[NapasLogin][Step 2] Cấu hình NAPAS bị thiếu.");
                    this.LastError = new IntegrationException(ErrorSource.Config, PARTNER,
                        "Thiếu cấu hình kết nối NAPAS trên máy chủ HIS (khóa MOS.MANAGER.NAPAS.BaseURI, MOS.MANAGER.NAPAS.PfxPath trong Web.config)");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(string.Format("[NapasLogin][Step 2] Failed to load config: {0}", ex));
                this.LastError = ex;
                return null;
            }
            string tokenUrl = null;
            try
            {
                tokenUrl = baseUri.TrimEnd('/') + "/apg/oauth2/token";
                Inventec.Common.Logging.LogSystem.Info(string.Format("[NapasLogin][Step 3] Final tokenUrl: {0}", tokenUrl));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(string.Format("[NapasLogin][Step 3] Failed to build URL: {0}", ex));
                this.LastError = ex;
                return null;
            }

            X509Certificate2 certificate = null;
            try
            {
                Inventec.Common.Logging.LogSystem.Debug(string.Format("[NapasLogin][Step 4] Loading certificate from path: {0}", pfxPath));
                certificate = new System.Security.Cryptography.X509Certificates.X509Certificate2(pfxPath, certPassword, 
                    X509KeyStorageFlags.UserKeySet | X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);
                Inventec.Common.Logging.LogSystem.Debug(string.Format(
                    "[NapasLogin][Step 4] Certificate loaded - Subject: {0}, Thumbprint: {1}, HasPrivateKey: {2}, Expiration: {3}",
                    certificate.Subject, certificate.Thumbprint, certificate.HasPrivateKey, certificate.NotAfter));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(string.Format("[NapasLogin][Step 4] Failed to load certificate: {0}", ex));
                // vCong 62522: chứng thư cài trên máy chủ HIS (sai đường dẫn/mật khẩu/không có khóa) - không phải lỗi phía NAPAS
                ErrorSource certSource = IntegrationErrorClassifier.Classify(ex);
                this.LastError = new IntegrationException(certSource == ErrorSource.Software ? ErrorSource.Server : certSource, PARTNER,
                    string.Format("Không nạp được chứng thư số kết nối NAPAS trên máy chủ HIS ({0}, khóa MOS.MANAGER.NAPAS.PfxPath/PrivateCertPass): {1}", pfxPath, ex.Message), ex);
                return null;
            }

            string postData = null;
            try
            {
                postData = string.Format(
                    "grant_type=client_credentials&client_id={0}&client_secret={1}",
                    Uri.EscapeDataString(BankUtil.NapasClientId),
                    Uri.EscapeDataString(BankUtil.NapasClientSecret)
                );
                // vCong 62522: không ghi client_secret ra log
                Inventec.Common.Logging.LogSystem.Info(string.Format("[NapasLogin][Step 6] POST data prepared: grant_type=client_credentials&client_id={0}&client_secret=***", BankUtil.NapasClientId));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(string.Format("[NapasLogin][Step 6] Failed to prepare POST data: {0}", ex));
                // NapasClientId/NapasClientSecret chưa cấu hình (Uri.EscapeDataString(null) ném ArgumentNullException)
                this.LastError = new IntegrationException(ErrorSource.Config, PARTNER, "Thiếu cấu hình tài khoản kết nối NAPAS trên máy chủ HIS (khóa MOS.MANAGER.Napas.ClientId, MOS.MANAGER.Napas.ClientSecret trong Web.config)", ex);
                return null;
            }
            HttpWebRequest request = null;
            try
            {
                request = (HttpWebRequest)WebRequest.Create(tokenUrl);
                request.Method = "POST";
                request.Accept = "application/json";
                request.ContentType = "application/x-www-form-urlencoded";
                request.ClientCertificates.Add(certificate);
                Inventec.Common.Logging.LogSystem.Debug("[NapasLogin][Step 5] HttpWebRequest created and certificate added.");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(string.Format("[NapasLogin][Step 5] Failed to create HttpWebRequest: {0}", ex));
                this.LastError = ex is UriFormatException
                    ? new IntegrationException(ErrorSource.Config, PARTNER, "Địa chỉ NAPAS trong cấu hình sai định dạng (khóa MOS.MANAGER.NAPAS.BaseURI): " + tokenUrl, ex)
                    : ex;
                return null;
            }


            try
            {
                using (var writer = new StreamWriter(request.GetRequestStream()))
                {
                    writer.Write(postData);
                    Inventec.Common.Logging.LogSystem.Debug(string.Format("[NapasLogin][Step 7] POST body written, Length={0}", postData.Length));
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(string.Format("[NapasLogin][Step 7] Failed to write POST body: {0}", ex));
                // Mở kết nối (DNS, TCP, SSL/TLS, chứng thư client) thất bại
                this.LastError = IntegrationHttpError.WrapCall(ex, PARTNER, tokenUrl);
                return null;
            }


            try
            {
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseContent = reader.ReadToEnd();
                    Inventec.Common.Logging.LogSystem.Info(string.Format("[NapasLogin][Step 8] Response received - Status: {0}", response.StatusCode));
                    Inventec.Common.Logging.LogSystem.Debug(string.Format("[NapasLogin][Step 8] Response Headers:\n{0}", response.Headers));
                    Inventec.Common.Logging.LogSystem.Info(string.Format("[NapasLogin][Step 8] Response Body: {0}", responseContent));

                    NapasLoginResult result = null;
                    try
                    {
                        result = JsonConvert.DeserializeObject<NapasLoginResult>(responseContent);
                    }
                    catch (Exception ex)
                    {
                        if (ex is JsonException) throw IntegrationHttpError.ParseError(PARTNER, tokenUrl, responseContent, ex);
                        throw;
                    }
                    Inventec.Common.Logging.LogSystem.Debug(
                        string.Format("[NapasLogin][Step 8] Deserialize result - AccessToken: {0}, TokenType: {1}, ExpiresIn: {2}",
                            result != null ? (string.IsNullOrEmpty(result.AccessToken) ? "(rong)" : "***") : "null",
                            result != null ? result.TokenType : "null",
                            result != null ? result.ExpiresIn.ToString() : "null"));
                    if (result == null || !result.IsSuccess)
                    {
                        // vCong 62522: NAPAS trả 200 nhưng không có access_token/token_type
                        this.LastError = new IntegrationException(ErrorSource.Partner, PARTNER,
                            "NAPAS không trả về mã xác thực (access_token) khi đăng nhập: " + IntegrationErrorMessage.Shorten(responseContent));
                    }
                    Inventec.Common.Logging.LogSystem.Info("[NapasLogin] Login process finished successfully.");
                    return result;
                }
            }
            catch (WebException ex)
            {
                string errorContent = "";
                if (ex.Response != null)
                {
                    using (var reader = new StreamReader(ex.Response.GetResponseStream()))
                    {
                        errorContent = reader.ReadToEnd();
                    }
                }
                Inventec.Common.Logging.LogSystem.Error(string.Format("[NapasLogin][Step 8] WebException: {0}, Response Body: {1}", ex.Message, errorContent));
                // vCong 62522: NAPAS trả HTTP lỗi (401/403 = sai tài khoản/chứng thư cấu hình...) hoặc không kết nối được
                HttpWebResponse httpResponse = ex.Response as HttpWebResponse;
                this.LastError = httpResponse != null
                    ? IntegrationHttpError.FromStatus(PARTNER, tokenUrl, (int)httpResponse.StatusCode, httpResponse.StatusDescription, errorContent)
                    : IntegrationHttpError.WrapCall(ex, PARTNER, tokenUrl);
                return null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(string.Format("[NapasLogin][Step 8] Exception: {0}", ex));
                this.LastError = IntegrationHttpError.WrapCall(ex, PARTNER, tokenUrl);
                return null;
            }
        }
        public NapasTransactionStatusResultTDO NapasCheckTranReqStatus(string accessToken, NapasCheckStatusRequestTDO request)
        {
            string baseUri = ConfigurationManager.AppSettings["MOS.MANAGER.NAPAS.BaseURI"];
            string checkStatusUrl = baseUri.TrimEnd('/') + "/apg/investigation";

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | SecurityProtocolType.Ssl3;

            var json = JsonConvert.SerializeObject(request);

            Inventec.Common.Logging.LogSystem.Info(string.Format("[NapasCheck] Request URL: {0}", checkStatusUrl));
            Inventec.Common.Logging.LogSystem.Info(string.Format("[NapasCheck] Request Payload: {0}", json));
            // vCong 62522: không ghi access token ra log
            Inventec.Common.Logging.LogSystem.Info(string.Format("[NapasCheck] AccessToken: {0}", string.IsNullOrEmpty(accessToken) ? "(rong)" : "***"));
            this.LastError = null;

            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                    HttpResponseMessage response = null;

                    try
                    {
                        response = client.PostAsync(checkStatusUrl, new StringContent(json, Encoding.UTF8, "application/json")).GetAwaiter().GetResult();
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(string.Format("[NapasCheck] HTTP request failed: {0}\nStackTrace: {1}\nInner: {2}",
                            ex.Message,
                            ex.StackTrace,
                            ex.InnerException != null ? ex.InnerException.Message : "null"));
                        throw;
                    }

                    string responseText = string.Empty;
                    try
                    {
                        responseText = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(string.Format("[NapasCheck] Error reading response: {0}\nStackTrace: {1}\nInner: {2}",
                            ex.Message,
                            ex.StackTrace,
                            ex.InnerException != null ? ex.InnerException.Message : "null"));
                    }

                    Inventec.Common.Logging.LogSystem.Info(string.Format("[NapasCheck] Response StatusCode: {0} - {1}", (int)response.StatusCode, response.StatusCode));
                    Inventec.Common.Logging.LogSystem.Info(string.Format("[NapasCheck] Response Content: {0}", responseText));

                    if (!response.IsSuccessStatusCode)
                    {
                        Inventec.Common.Logging.LogSystem.Error(string.Format("[NapasCheck] Status not success: {0} - {1}", (int)response.StatusCode, responseText));
                        this.LastError = IntegrationHttpError.FromStatus(PARTNER, checkStatusUrl, (int)response.StatusCode, response.ReasonPhrase, responseText);
                        return null;
                    }

                    try
                    {
                        var result = JsonConvert.DeserializeObject<NapasTransactionStatusResultTDO>(responseText);
                        Inventec.Common.Logging.LogSystem.Info(string.Format("[NapasCheck] Deserialize OK: {0}", JsonConvert.SerializeObject(result)));
                        if (result == null)
                        {
                            this.LastError = IntegrationHttpError.ParseError(PARTNER, checkStatusUrl, responseText, null);
                        }
                        return result;
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error(string.Format("[NapasCheck] Deserialize failed: {0}\nStackTrace: {1}\nResponseText: {2}",
                            ex.Message,
                            ex.StackTrace,
                            responseText));
                        this.LastError = IntegrationHttpError.ParseError(PARTNER, checkStatusUrl, responseText, ex);
                        return null;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(string.Format("[NapasCheck] Outer exception: {0}\nStackTrace: {1}\nInner: {2}",
                    ex.Message,
                    ex.StackTrace,
                    ex.InnerException != null ? ex.InnerException.Message : "null"));
                this.LastError = IntegrationHttpError.WrapCall(ex, PARTNER, checkStatusUrl);
                return null;
            }
        }
    }
}
