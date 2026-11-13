using Inventec.Common.Logging;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.BIDV
{
    public class BIDVProcessorUtil
    {
        internal static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("BIDV");

        //vCong 62522: ly do lay token BIDV that bai gan nhat tren thread hien tai (lop static, moi request MOS chay tren 1 thread)
        [ThreadStatic]
        private static Exception _lastTokenError;

        /// <summary>
        /// vCong 62522: lý do (đã gắn nguồn lỗi) của lần lấy token BIDV gần nhất trên luồng hiện tại; null nếu thành công/không gọi.
        /// Đọc ngay sau khi VerifyToken()/VerifyTokenIBank() trả false để báo cho người dùng:
        /// IntegrationErrorUtil.SetException(param, en, BIDVProcessorUtil.PARTNER, BIDVProcessorUtil.LastTokenError).
        /// </summary>
        public static Exception LastTokenError
        {
            get { return _lastTokenError; }
        }

        private static BIDVTokenModel _token { get; set; }
        public static BIDVTokenModel Token
        {
            get { return _token; }
        }

        //IBank
        //AccessCode chi ton tai 5phut
        private static string _accessCode { get; set; }
        public static string AccessCode
        {
            get { return _accessCode; }
        }

        private static BIDVIBankTokenModel _iBankToken { get; set; }
        public static BIDVIBankTokenModel IbankToken
        {
            get { return _iBankToken; }
        }

        internal static bool VerifyTokenIBank()
        {
            if (_iBankToken == null)
            {
                SetTokenIBank();
                return (_iBankToken != null);
            }

            DateTime dt = UnixToLocalDateTime(_iBankToken.consented_on).AddSeconds((_iBankToken.expires_in - 20));//Tru 10s cho chac an
            if (dt > DateTime.Now)
            {
                return true;
            }
            SetTokenIBank();
            return (_iBankToken != null);
        }

        private static void SetTokenIBank()
        {
            var tmp = getTokenIBank();
            _iBankToken = tmp;
        }

        private static BIDVIBankTokenModel getTokenIBank()
        {
            BIDVIBankTokenModel result = null;
            _lastTokenError = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(BIDVUtil.BIDV_ClientId) && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_ClientSecret) && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_GetTokenUrl))
                {
                    using (HttpClient client = new HttpClient())
                    {
                        HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, BIDVUtil.BIDV_GetTokenUrl);
                        var collection = new List<KeyValuePair<string, string>>();
                        collection.Add(new KeyValuePair<string, string>("grant_type", "client_credentials"));
                        collection.Add(new KeyValuePair<string, string>("client_id", BIDVUtil.BIDV_ClientId));
                        collection.Add(new KeyValuePair<string, string>("client_secret", BIDVUtil.BIDV_ClientSecret));
                        collection.Add(new KeyValuePair<string, string>("scope", "read"));
                        FormUrlEncodedContent content = new FormUrlEncodedContent(collection);
                        request.Content = content;
                        var resp = client.SendAsync(request).Result;

                        if (!resp.IsSuccessStatusCode)
                        {
                            LogSystem.Error(string.Format("Loi khi goi API BIDV GetToken: {0}. StatusCode: {1}.", BIDVUtil.BIDV_GetTokenUrl, resp.StatusCode.GetHashCode()));
                            _lastTokenError = IntegrationHttpError.FromStatus(PARTNER, BIDVUtil.BIDV_GetTokenUrl, resp);
                        }
                        string responseData = "";
                        try
                        {
                            responseData = resp.Content.ReadAsStringAsync().Result;
                            result = Newtonsoft.Json.JsonConvert.DeserializeObject<BIDVIBankTokenModel>(responseData);
                            if (result == null)
                            {
                                Inventec.Common.Logging.LogSystem.Error("Gọi api BIDV GetToken that bai. responseData: " + responseData);
                                if (_lastTokenError == null) _lastTokenError = IntegrationHttpError.ParseError(PARTNER, BIDVUtil.BIDV_GetTokenUrl, responseData, null);
                            }
                        }
                        catch (Exception ex)
                        {
                            Inventec.Common.Logging.LogSystem.Error("Gọi api BIDV GetToken that bai. responseData: " + responseData, ex);
                            if (_lastTokenError == null)
                            {
                                _lastTokenError = ex is Newtonsoft.Json.JsonException
                                    ? IntegrationHttpError.ParseError(PARTNER, BIDVUtil.BIDV_GetTokenUrl, responseData, ex)
                                    : IntegrationHttpError.WrapCall(ex, PARTNER, BIDVUtil.BIDV_GetTokenUrl);
                            }
                            return null;
                        }
                    }
                }
                else
                {
                    _lastTokenError = new IntegrationException(ErrorSource.Config, PARTNER,
                        "Thiếu cấu hình kết nối BIDV trên máy chủ HIS (khóa MOS.MANAGER.BIDV.ClientId, ClientSecret, UrlGetToken trong Web.config)");
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                _lastTokenError = IntegrationHttpError.WrapCall(ex, PARTNER, BIDVUtil.BIDV_GetTokenUrl);
            }
            return result;
        }




        internal static bool VerifyToken()
        {
            if (_token == null)
            {
                SetToken();
                return (_token != null);
            }

            DateTime dt = UnixToLocalDateTime(_token.consented_on).AddSeconds((_token.expires_in - 20));//Tru 10s cho chac an
            if (dt > DateTime.Now)
            {
                return true;
            }
            SetToken();
            return (_token != null);
        }

        private static void SetToken()
        {
            var tmp = getToken();
            _token = tmp;
        }

        private static BIDVTokenModel getToken()
        {
            BIDVTokenModel result = null;
            _lastTokenError = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(BIDVUtil.BIDV_ClientId) && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_ClientSecret) && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_GetTokenUrl))
                {
                    using (HttpClient client = new HttpClient())
                    {
                        HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, BIDVUtil.BIDV_GetTokenUrl);
                        var collection = new List<KeyValuePair<string, string>>();
                        collection.Add(new KeyValuePair<string, string>("grant_type", "client_credentials"));
                        collection.Add(new KeyValuePair<string, string>("client_id", BIDVUtil.BIDV_ClientId));
                        collection.Add(new KeyValuePair<string, string>("client_secret", BIDVUtil.BIDV_ClientSecret));
                        collection.Add(new KeyValuePair<string, string>("scope", "read"));
                        FormUrlEncodedContent content = new FormUrlEncodedContent(collection);
                        request.Content = content;
                        var resp = client.SendAsync(request).Result;

                        if (!resp.IsSuccessStatusCode)
                        {
                            LogSystem.Error(string.Format("Loi khi goi API BIDV GetToken: {0}. StatusCode: {1}.", BIDVUtil.BIDV_GetTokenUrl, resp.StatusCode.GetHashCode()));
                            _lastTokenError = IntegrationHttpError.FromStatus(PARTNER, BIDVUtil.BIDV_GetTokenUrl, resp);
                        }
                        string responseData = "";
                        try
                        {
                            responseData = resp.Content.ReadAsStringAsync().Result;
                            result = Newtonsoft.Json.JsonConvert.DeserializeObject<BIDVTokenModel>(responseData);
                            if (result == null)
                            {
                                Inventec.Common.Logging.LogSystem.Error("Gọi api BIDV GetToken that bai. responseData: " + responseData);
                                if (_lastTokenError == null) _lastTokenError = IntegrationHttpError.ParseError(PARTNER, BIDVUtil.BIDV_GetTokenUrl, responseData, null);
                            }
                        }
                        catch (Exception ex)
                        {
                            Inventec.Common.Logging.LogSystem.Error("Gọi api BIDV GetToken that bai. responseData: " + responseData, ex);
                            if (_lastTokenError == null)
                            {
                                _lastTokenError = ex is Newtonsoft.Json.JsonException
                                    ? IntegrationHttpError.ParseError(PARTNER, BIDVUtil.BIDV_GetTokenUrl, responseData, ex)
                                    : IntegrationHttpError.WrapCall(ex, PARTNER, BIDVUtil.BIDV_GetTokenUrl);
                            }
                            return null;
                        }
                    }
                }
                else
                {
                    _lastTokenError = new IntegrationException(ErrorSource.Config, PARTNER,
                        "Thiếu cấu hình kết nối BIDV trên máy chủ HIS (khóa MOS.MANAGER.BIDV.ClientId, ClientSecret, UrlGetToken trong Web.config)");
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                _lastTokenError = IntegrationHttpError.WrapCall(ex, PARTNER, BIDVUtil.BIDV_GetTokenUrl);
            }
            return result;
        }

        internal static DateTime UnixToLocalDateTime(long unitTime)
        {
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            DateTime dt = dateTime.AddSeconds(unitTime).ToLocalTime();
            return dt;
        }

        internal static BIDVPayloadModel JWEEncode(string jsonData)
        {
            byte[] key_bytes = StringToByteArray(BIDVUtil.BIDV_JWEEncryptKey);


            var x = Jose.JWT.Encode(jsonData, key_bytes, Jose.JweAlgorithm.A256KW, Jose.JweEncryption.A128GCM);
            var sp = x.Split('.');
            BIDVPayloadModel rs = new BIDVPayloadModel();
            BIDVRecipientModel recipient = new BIDVRecipientModel();
            recipient.header = new BIDVHeaderModel();
            recipient.encrypted_key = sp[1];
            rs.recipients = new List<BIDVRecipientModel> { recipient };
            rs.@protected = sp[0];
            rs.iv = sp[2];
            rs.ciphertext = sp[3];
            rs.tag = sp[4];
            return rs;
        }

        internal static string JWSSignature(string jsonData)
        {
            X509Certificate2 signerCert = signerCert = new X509Certificate2(BIDVUtil.BIDV_PrivateCertPath, BIDVUtil.BIDV_PrivateCertPass, X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.Exportable);

            RSACryptoServiceProvider privateKey = (RSACryptoServiceProvider)signerCert.PrivateKey;
            RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
            rsa.ImportParameters(privateKey.ExportParameters(true));
            var signature = Jose.JWT.Encode(jsonData, rsa, Jose.JwsAlgorithm.RS256);
            int idx1 = signature.IndexOf('.');
            int idx2 = signature.LastIndexOf('.');
            signature = signature.Remove(idx1 + 1, idx2 - (idx1 + 1));
            return signature;
        }

        private static byte[] StringToByteArray(string hex)
        {
            return Enumerable.Range(0, hex.Length)
                             .Where(x => x % 2 == 0)
                             .Select(x => Convert.ToByte(hex.Substring(x, 2), 16))
                             .ToArray();
        }
    
    }

}
