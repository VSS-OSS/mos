using Inventec.Common.Logging;
using MOS.BankHub.VPBank;
using MOS.MANAGER.Base.IntegrationError;
using MOS.TDO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace MOS.MANAGER.HisTransReq.QrPayment.VPBank
{
    /// <summary>
    /// Goi API QR VPBank theo tai lieu "MSA - API Specification QR Payment v1.7":
    /// - GetToken: khong ma hoa, khong ky
    /// - Cac API con lai: body {"data": ma hoa} + header x-jws-signature; response 2xx duoc ma hoa va ky
    /// </summary>
    internal class VPBankClient
    {
        private const string HEADER_SIGNATURE = "x-jws-signature";
        private const string HEADER_REQUEST_ID = "x-request-id";
        //Lay token moi truoc khi het han 60s
        private const int TOKEN_EXPIRE_BUFFER_SECONDS = 60;

        private static readonly object tokenLock = new object();
        private static string cachedToken;
        private static DateTime cachedTokenExpireAt = DateTime.MinValue;

        private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        internal static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("VPBank");

        //vCong 62522: ly do that bai cua lan goi gan nhat tren luong (thread) hien tai. Lop static nen dung ThreadStatic
        //de cac request song song khong de len nhau (moi request MOS chay dong bo tren 1 thread).
        [ThreadStatic]
        private static Exception lastError;

        /// <summary>
        /// vCong 62522: ly do that bai (da gan nguon loi) cua lan goi GetToken/Post gan nhat tren thread hien tai; null neu thanh cong.
        /// Caller dung IntegrationErrorUtil.SetException(param, en, VPBankClient.PARTNER, VPBankClient.LastError) de bao cho nguoi dung.
        /// </summary>
        internal static Exception LastError
        {
            get { return lastError; }
        }

        internal static bool IsConfigured(string url)
        {
            bool valid = !string.IsNullOrWhiteSpace(url)
                && !string.IsNullOrWhiteSpace(BankUtil.VPBankUrlGetToken)
                && !string.IsNullOrWhiteSpace(BankUtil.VPBankAuthorizationBasic)
                && BankUtil.IsVPBankCryptoConfigured();
            if (!valid)
            {
                LogSystem.Error("Thieu cau hinh ket noi VPBank (MOS.MANAGER.VPBank.UrlGetToken/AuthorizationBasic/PartnerPrivateKeyPath/PublicKeyPath hoac url api).");
            }
            return valid;
        }

        internal static bool GetToken(ref string token)
        {
            lastError = null;
            try
            {
                lock (tokenLock)
                {
                    if (!string.IsNullOrEmpty(cachedToken) && DateTime.Now < cachedTokenExpireAt)
                    {
                        token = cachedToken;
                        return true;
                    }

                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | (SecurityProtocolType)768 | (SecurityProtocolType)192;
                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Clear();
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", BankUtil.VPBankAuthorizationBasic);
                        var formData = new List<KeyValuePair<string, string>>
                        {
                            new KeyValuePair<string, string>("grant_type", BankUtil.VPBank__Grant_Type),
                            new KeyValuePair<string, string>("scope", BankUtil.VPBank__Scope)
                        };
                        using (var content = new FormUrlEncodedContent(formData))
                        {
                            content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                            HttpResponseMessage resp = client.PostAsync(BankUtil.VPBankUrlGetToken, content).Result;
                            string responseData = resp.Content.ReadAsStringAsync().Result;

                            if (!resp.IsSuccessStatusCode)
                            {
                                LogSystem.Error(string.Format("VPBank token loi. HttpStatus: {0}. Response: {1}", (int)resp.StatusCode, responseData));
                                lastError = IntegrationHttpError.FromStatus(PARTNER, BankUtil.VPBankUrlGetToken, (int)resp.StatusCode, resp.ReasonPhrase, responseData);
                                return false;
                            }

                            QrPaymentVPBankGetTokenResultTDO result = null;
                            try
                            {
                                result = JsonConvert.DeserializeObject<QrPaymentVPBankGetTokenResultTDO>(responseData);
                            }
                            catch (Exception exParse)
                            {
                                //Khong dua noi dung phan hoi vao thong bao vi co the chua token
                                lastError = new IntegrationException(ErrorSource.Partner, PARTNER, "Phản hồi lấy token của VPBank không đúng định dạng (" + exParse.Message + ")", exParse);
                                throw;
                            }
                            if (result == null || string.IsNullOrEmpty(result.access_token))
                            {
                                LogSystem.Error("VPBank token response khong co access_token: " + responseData);
                                lastError = new IntegrationException(ErrorSource.Partner, PARTNER, "Phản hồi lấy token của VPBank không có access_token (" + BankUtil.VPBankUrlGetToken + ")");
                                return false;
                            }

                            long expiresIn = result.expires_in > TOKEN_EXPIRE_BUFFER_SECONDS ? result.expires_in - TOKEN_EXPIRE_BUFFER_SECONDS : 0;
                            cachedToken = result.access_token;
                            cachedTokenExpireAt = DateTime.Now.AddSeconds(expiresIn);
                            token = cachedToken;
                            return true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                if (lastError == null)
                {
                    lastError = IntegrationHttpError.WrapCall(ex, PARTNER, BankUtil.VPBankUrlGetToken);
                }
                return false;
            }
        }

        private static void ClearToken()
        {
            lock (tokenLock)
            {
                cachedToken = null;
                cachedTokenExpireAt = DateTime.MinValue;
            }
        }

        /// <summary>
        /// Ma hoa + ky request, goi VPBank, verify + giai ma response.
        /// </summary>
        /// <param name="plainResponse">Response sau giai ma (HTTP 2xx) hoac body loi (khac 2xx, khong ma hoa)</param>
        /// <param name="httpStatus">HTTP status VPBank tra ve, 0 neu khong goi duoc</param>
        internal static bool Post<TRes>(string url, object requestData, string logName, ref TRes result, ref string plainResponse, ref int httpStatus) where TRes : class
        {
            lastError = null;
            //vCong 62522: buoc dang thuc hien de phan loai exception (ma hoa/ky tren may chu HIS, goi API, giai ma phan hoi)
            int stage = 0;
            try
            {
                string token = null;
                if (!GetToken(ref token))
                {
                    LogSystem.Error("VPBank lay token that bai: " + logName);
                    if (lastError == null) lastError = IntegrationHttpError.NoResponse(PARTNER, "lấy token");
                    return false;
                }

                string plainRequest = JsonConvert.SerializeObject(requestData, SerializerSettings);
                LogSystem.Info(string.Format("VPBank {0} input: {1}", logName, plainRequest));

                stage = 1;
                string signature = null;
                string body = VPBankCrypto.EncryptAndSign(plainRequest, BankUtil.VPBankPublicKeyPath, BankUtil.VPBankPartnerPrivateKeyPath, out signature);

                stage = 2;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | (SecurityProtocolType)768 | (SecurityProtocolType)192;
                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Clear();
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    httpClient.DefaultRequestHeaders.Add(HEADER_REQUEST_ID, Guid.NewGuid().ToString());
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation(HEADER_SIGNATURE, signature);
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var content = new StringContent(body, Encoding.UTF8, "application/json");
                    HttpResponseMessage resp = httpClient.PostAsync(url, content).Result;
                    httpStatus = (int)resp.StatusCode;
                    string responseData = resp.Content.ReadAsStringAsync().Result;

                    //Khac 2xx: VPBank khong ma hoa, body dang {status, errorCode, errorMessage, path, timestamp}
                    if (!resp.IsSuccessStatusCode)
                    {
                        plainResponse = responseData;
                        LogSystem.Error(string.Format("VPBank {0} loi. HttpStatus: {1}. Response: {2}", logName, httpStatus, responseData));
                        lastError = IntegrationHttpError.FromStatus(PARTNER, url, httpStatus, resp.ReasonPhrase, responseData);
                        if (resp.StatusCode == HttpStatusCode.Unauthorized)
                        {
                            ClearToken();
                        }
                        return false;
                    }

                    stage = 3;
                    string responseSignature = GetHeader(resp, HEADER_SIGNATURE);
                    plainResponse = VPBankCrypto.VerifyAndDecrypt(responseData, responseSignature, BankUtil.VPBankPublicKeyPath, BankUtil.VPBankPartnerPrivateKeyPath);
                    LogSystem.Info(string.Format("VPBank {0} response: {1}", logName, plainResponse));

                    stage = 4;
                    result = JsonConvert.DeserializeObject<TRes>(plainResponse);
                    if (result == null)
                    {
                        lastError = IntegrationHttpError.ParseError(PARTNER, url, plainResponse, null);
                    }
                    return result != null;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error("VPBank goi api that bai: " + logName);
                LogSystem.Error(ex);
                lastError = ClassifyPostError(ex, stage, url, plainResponse);
                return false;
            }
        }

        /// <summary>vCong 62522: gan nguon loi cho exception khi goi VPBank theo buoc dang thuc hien.</summary>
        private static Exception ClassifyPostError(Exception ex, int stage, string url, string plainResponse)
        {
            Exception root = IntegrationErrorClassifier.GetRoot(ex);
            if (stage == 1)
            {
                return new IntegrationException(ErrorSource.Server, PARTNER,
                    "Không mã hóa/ký được dữ liệu gửi VPBank bằng khóa cấu hình trên máy chủ HIS (MOS.MANAGER.VPBank.PublicKeyPath, MOS.MANAGER.VPBank.PartnerPrivateKeyPath): "
                    + (root != null ? root.Message : ex.Message), ex);
            }
            if (stage == 3)
            {
                if (root is System.Security.SecurityException)
                {
                    return new IntegrationException(ErrorSource.Config, PARTNER,
                        "Chữ ký (x-jws-signature) trên phản hồi của VPBank không khớp khóa công khai VPBank cấu hình trên máy chủ HIS (MOS.MANAGER.VPBank.PublicKeyPath)", ex);
                }
                if (root is FormatException)
                {
                    return new IntegrationException(ErrorSource.Partner, PARTNER,
                        "Phản hồi của VPBank (" + url + ") không đúng định dạng mã hóa: " + root.Message, ex);
                }
                return new IntegrationException(ErrorSource.Server, PARTNER,
                    "Không giải mã/xác thực được phản hồi của VPBank bằng khóa cấu hình trên máy chủ HIS (MOS.MANAGER.VPBank.PartnerPrivateKeyPath, MOS.MANAGER.VPBank.PublicKeyPath): "
                    + (root != null ? root.Message : ex.Message), ex);
            }
            if (stage == 4 && ex is JsonException)
            {
                return IntegrationHttpError.ParseError(PARTNER, url, plainResponse, ex);
            }
            return IntegrationHttpError.WrapCall(ex, PARTNER, url);
        }

        private static string GetHeader(HttpResponseMessage resp, string name)
        {
            IEnumerable<string> values;
            if (resp.Headers.TryGetValues(name, out values))
            {
                return values.FirstOrDefault();
            }
            if (resp.Content != null && resp.Content.Headers.TryGetValues(name, out values))
            {
                return values.FirstOrDefault();
            }
            return null;
        }
    }
}
