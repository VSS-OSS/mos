using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.TDO;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace MOS.MANAGER.HisTransReq.TCB
{
    /// <summary>
    /// Bao goi HTTP toi cong QR247 cua Techcombank / OneMount.
    /// Lo tron goi: lay token -> ma hoa body -> ky so -> goi -> verify chu ky -> giai ma response.
    ///
    /// Moi phuong thuc public tra ve true/false. Chi tiet loi ghi vao log.
    /// Ma loi nghiep vu cua TCB lay qua tham so out lastMetaCode de caller xu ly rieng
    /// (vi du 4000010 = khong duoc phep huy, 4000024 = trung order_id).
    /// </summary>
    internal class TCBApiClient : BusinessBase
    {
        /// <summary>Ma loi meta.code cua lan goi gan nhat. Bang 0 neu loi ha tang (khong nhan duoc meta).</summary>
        internal int LastMetaCode { get; private set; }

        /// <summary>Noi dung meta.message cua lan goi gan nhat.</summary>
        internal string LastMetaMessage { get; private set; }

        /// <summary>
        /// vCong 62522: ly do that bai cua lan goi gan nhat, da gan nguon loi (IntegrationException). Null neu thanh cong.
        /// Loi nghiep vu (meta.code != 200000) cung co LastError (nguon: phia ngan hang) - caller co the xu ly rieng theo LastMetaCode.
        /// Caller dung IntegrationErrorUtil.SetException(param, en, TCBApiClient.PARTNER, LastError) (kiem tra LastErrorReported truoc).
        /// </summary>
        internal Exception LastError { get; private set; }

        /// <summary>
        /// vCong 62522: true neu client DA dua thong bao loi (co nguon loi) vao param cho lan goi gan nhat
        /// (hien chi khi lay token that bai - giu nhu cu la client tu bao HisTransReq_LayTokenThatBai). Caller khong bao them.
        /// </summary>
        internal bool LastErrorReported { get; private set; }

        internal static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("Techcombank");

        /// <summary>
        /// Bo qua cac truong null khi serialize request.
        /// Dac ta TCB co nhieu truong tuy chon (source, cqr_code, user_id, callback_url, audience...);
        /// gui len voi gia tri null hoac chuoi rong se bi tra loi 4000001 "Invalid parameter".
        /// </summary>
        private static readonly JsonSerializerSettings TCB_JSON_SETTINGS = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        internal TCBApiClient(CommonParam param)
            : base(param)
        {
        }

        #region API

        /// <summary>4.1 Get access token. Khong dung cache - cache nam o TCBUtil.</summary>
        internal bool GetToken(ref TCBTokenDataTDO result)
        {
            TCBTokenRequestTDO body = new TCBTokenRequestTDO
            {
                client_id = BankUtil.TCBClientId,
                client_secret = BankUtil.TCBClientSecret,
                grant_type = BankUtil.TCB_GRANT_TYPE,
                audience = BankUtil.TCBAudience
            };
            return Call(BankUtil.TCBUrlGetToken, body, false, false, ref result);
        }

        /// <summary>4.2 Init transaction - sinh ma QR.</summary>
        internal bool Init(TCBInitRequestTDO body, ref TCBInitResultTDO result)
        {
            return Call(BankUtil.TCBUrlInit, body, true, true, ref result);
        }

        /// <summary>4.5 Inquiry transaction - truy van trang thai giao dich.</summary>
        internal bool Inquiry(TCBInquiryRequestTDO body, ref TCBInquiryResultTDO result)
        {
            return Call(BankUtil.TCBUrlInquiry, body, true, true, ref result);
        }

        /// <summary>4.4 Cancel transaction - huy ma QR.</summary>
        internal bool Cancel(TCBCancelRequestTDO body, ref TCBCancelResultTDO result)
        {
            return Call(BankUtil.TCBUrlCancel, body, true, true, ref result);
        }

        #endregion

        #region Ha tang

        private bool Call<TReq, TRes>(string url, TReq body, bool needAuth, bool allowTokenRetry, ref TRes result)
            where TRes : class
        {
            if (!CallOnce(url, body, needAuth, ref result))
            {
                // Token het han / khong hop le -> xoa cache, lay lai va thu DUNG 1 lan
                if (allowTokenRetry && IsTokenError(LastMetaCode))
                {
                    LogSystem.Warn("TCB: token khong hop le (code=" + LastMetaCode + "), lay token moi va thu lai 1 lan. url=" + url);
                    TCBUtil.InvalidateToken();
                    return CallOnce(url, body, needAuth, ref result);
                }
                return false;
            }
            return true;
        }

        /// <summary>Phan hoi co giong JSON khong (cong TCB luon tra ve object).</summary>
        private static bool LooksLikeJson(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return false;
            char c = raw.TrimStart()[0];
            return c == '{' || c == '[';
        }

        /// <summary>Gom nhieu dong/khoang trang thanh 1 dong de trich vao log cho gon.</summary>
        private static string OneLine(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            return System.Text.RegularExpressions.Regex.Replace(raw, @"\s+", " ").Trim();
        }

        /// <summary>
        /// Dung thong bao log cho truong hop khong goi duoc toi ung dung cua ngan hang
        /// (bi chan, sai duong dan, cong dang loi...). Muc tieu: nhin log la biet phai lam gi.
        /// </summary>
        private static string BuildInfraErrorMessage(string url, string requestId, int httpCode, string raw)
        {
            string hint;
            bool isCloudflare = !string.IsNullOrEmpty(raw)
                && raw.IndexOf("Cloudflare", StringComparison.OrdinalIgnoreCase) >= 0;

            if (httpCode == 403 && isCloudflare)
            {
                hint = "BI CLOUDFLARE CUA NGAN HANG CHAN. Gan nhu chac chan do IP duong ra cua may chu "
                     + "chua duoc OneMount/TCB whitelist cho moi truong nay. Can gui IP public cua server cho TCB de mo. "
                     + "Day KHONG phai loi sai chu ky hay sai cau hinh khoa.";
            }
            else if (httpCode == 401 || httpCode == 403)
            {
                hint = "Bi tu choi truy cap o tang mang. Kiem tra whitelist IP / firewall / proxy.";
            }
            else if (httpCode == 404)
            {
                hint = "Khong tim thay tai nguyen. Kiem tra BaseURI va duong dan API trong Web.config.";
            }
            else if (httpCode == 502 || httpCode == 503 || httpCode == 504)
            {
                hint = "Cong thanh toan dang loi hoac bao tri. Thu lai sau, neu keo dai thi lien he TCB.";
            }
            else
            {
                hint = "Phan hoi khong phai JSON. Kiem tra BaseURI co tro dung cong thanh toan khong "
                     + "(co the dang bi proxy/captive portal chan).";
            }

            return string.Format("TCB: KHONG GOI DUOC API. url={0} reqId={1} http={2}. {3} Trich phan hoi: {4}",
                url, requestId, httpCode, hint, TCBUtil.Truncate(OneLine(raw), 300));
        }

        private static bool IsTokenError(int metaCode)
        {
            return metaCode == BankUtil.TCB_CODE_TOKEN_EXPIRED
                || metaCode == BankUtil.TCB_CODE_TOKEN_INVALID
                || metaCode == BankUtil.TCB_CODE_TOKEN_REQUIRED
                || metaCode == BankUtil.TCB_CODE_UNAUTHORIZED;
        }

        /// <summary>BaseURI + duong dan API de hien thi trong thong bao loi.</summary>
        private static string FullUrl(string path)
        {
            if (string.IsNullOrWhiteSpace(BankUtil.TCBBaseURI) || string.IsNullOrWhiteSpace(path) || path.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return path;
            return BankUtil.TCBBaseURI.TrimEnd('/') + "/" + path.TrimStart('/');
        }

        /// <summary>
        /// vCong 62522: lay token that bai. HTTP 400/401/403 hoac khong ro ly do → loi dang nhap (ClientId/ClientSecret/Audience cau hinh tai vien);
        /// con lai (mat ket noi, TCB tra ma loi, khoa PEM tren may chu...) giu nguon loi da phan loai.
        /// </summary>
        internal static void SetTokenError(CommonParam param, LibraryMessage.Message.Enum en, IntegrationPartner partner, Exception tokenError)
        {
            IntegrationException known = tokenError as IntegrationException;
            if (tokenError == null || (known != null && (known.StatusCode == 400 || known.StatusCode == 401 || known.StatusCode == 403)))
            {
                IntegrationErrorUtil.SetLoginError(param, en, partner, tokenError != null ? tokenError.Message : null);
            }
            else
            {
                IntegrationErrorUtil.SetException(param, en, partner, tokenError);
            }
        }

        private bool CallOnce<TReq, TRes>(string url, TReq body, bool needAuth, ref TRes result)
            where TRes : class
        {
            LastMetaCode = 0;
            LastMetaMessage = null;
            LastError = null;
            LastErrorReported = false;

            string requestId = Guid.NewGuid().ToString("N");
            Stopwatch sw = Stopwatch.StartNew();
            string fullUrl = FullUrl(url);
            //vCong 62522: da bat dau goi API chua (truoc do la doc khoa PEM, ma hoa, ky tren may chu HIS)
            bool calling = false;

            try
            {
                if (!TCBUtil.IsConnectionConfigured())
                {
                    LogSystem.Error("TCB: thieu thong tin cau hinh ket noi (URL / client / duong dan khoa PEM)");
                    LastError = new IntegrationException(ErrorSource.Config, PARTNER,
                        "Thiếu cấu hình kết nối Techcombank trong web.config của MOS (MOS.MANAGER.TCB.BaseURI, ClientId, ClientSecret, PrivateKeyPath, PublicKeyPath) hoặc không tìm thấy file khóa PEM trên máy chủ HIS");
                    return false;
                }

                string plain = JsonConvert.SerializeObject(body, TCB_JSON_SETTINGS);

                //Log noi dung request truoc khi ma hoa de do soat loi validate cua ngan hang.
                //KHONG log voi API lay token vi body chua client_secret.
                if (needAuth)
                {
                    LogSystem.Debug("TCB request plain (reqId=" + requestId + "): " + plain);
                }

                string data;
                string signature;
                try
                {
                    data = TCBCrypto.Encrypt(plain, TCBUtil.OmPublicKey);
                    signature = TCBCrypto.Sign(data, TCBUtil.HisPrivateKey);
                }
                catch (Exception exKey)
                {
                    Exception root = IntegrationErrorClassifier.GetRoot(exKey);
                    LastError = new IntegrationException(ErrorSource.Server, PARTNER,
                        "Không đọc được khóa PEM hoặc không mã hóa/ký được dữ liệu gửi Techcombank trên máy chủ HIS (MOS.MANAGER.TCB.PublicKeyPath, MOS.MANAGER.TCB.PrivateKeyPath): "
                        + (root != null ? root.Message : exKey.Message), exKey);
                    throw;
                }

                string accessToken = null;
                if (needAuth)
                {
                    Exception tokenError = null;
                    accessToken = TCBUtil.GetAccessToken(param, ref tokenError);
                    if (string.IsNullOrWhiteSpace(accessToken))
                    {
                        //vCong 62522: van bao HisTransReq_LayTokenThatBai nhu cu nhung kem nguon loi va ly do
                        LastError = tokenError ?? IntegrationHttpError.NoResponse(PARTNER, "lấy token");
                        SetTokenError(param, LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, PARTNER, tokenError);
                        LastErrorReported = true;
                        return false;
                    }
                }
                calling = true;

                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls
                                                      | SecurityProtocolType.Tls11
                                                      | SecurityProtocolType.Tls12;

                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(BankUtil.TCBBaseURI);
                    client.Timeout = TimeSpan.FromSeconds(TCBUtil.TimeoutSecond);
                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("Signature", signature);
                    if (needAuth)
                    {
                        client.DefaultRequestHeaders.Add("x-request-id", requestId);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                    }

                    string envelope = JsonConvert.SerializeObject(new TCBEnvelopeRequestTDO { data = data });
                    using (StringContent content = new StringContent(envelope, Encoding.UTF8, "application/json"))
                    {
                        HttpResponseMessage resp = client.PostAsync(url, content).Result;
                        string raw = resp.Content.ReadAsStringAsync().Result;
                        sw.Stop();

                        LogSystem.Info(string.Format("TCB CALL url={0} reqId={1} http={2} elapsed={3}ms",
                            url, requestId, (int)resp.StatusCode, sw.ElapsedMilliseconds));

                        if (string.IsNullOrWhiteSpace(raw))
                        {
                            LogSystem.Error(string.Format(
                                "TCB: KHONG GOI DUOC API. url={0} reqId={1} http={2}. Phan hoi rong. Kiem tra BaseURI va ket noi mang.",
                                url, requestId, (int)resp.StatusCode));
                            LastError = resp.IsSuccessStatusCode
                                ? IntegrationHttpError.NoResponse(PARTNER, "gọi " + fullUrl)
                                : IntegrationHttpError.FromStatus(PARTNER, fullUrl, (int)resp.StatusCode, resp.ReasonPhrase, raw);
                            return false;
                        }

                        //Phan hoi khong phai JSON (thuong la trang chan cua Cloudflare/WAF, proxy, hoac sai BaseURI).
                        //Chan tu day de khong dump ca trang HTML + stack trace JsonReaderException vao log,
                        //va de ghi ro nguyen nhan that thay vi chi bao "lay token that bai".
                        if (!LooksLikeJson(raw))
                        {
                            LogSystem.Error(BuildInfraErrorMessage(url, requestId, (int)resp.StatusCode, raw));
                            LastError = BuildInfraError(fullUrl, resp, raw);
                            return false;
                        }

                        TCBEnvelopeResponseTDO env = null;
                        try
                        {
                            env = JsonConvert.DeserializeObject<TCBEnvelopeResponseTDO>(raw);
                        }
                        catch (Exception exParse)
                        {
                            LogSystem.Error("TCB: khong parse duoc response JSON. url=" + url + " reqId=" + requestId
                                + " http=" + (int)resp.StatusCode
                                + " raw=" + TCBUtil.Truncate(raw, 1000));
                            LogSystem.Error(exParse);
                            LastError = resp.IsSuccessStatusCode
                                ? IntegrationHttpError.ParseError(PARTNER, fullUrl, raw, exParse)
                                : IntegrationHttpError.FromStatus(PARTNER, fullUrl, (int)resp.StatusCode, resp.ReasonPhrase, raw);
                            return false;
                        }

                        if (env == null || env.meta == null)
                        {
                            LogSystem.Error("TCB: response thieu meta. url=" + url + " reqId=" + requestId
                                + " raw=" + TCBUtil.Truncate(raw, 2000));
                            LastError = resp.IsSuccessStatusCode
                                ? IntegrationHttpError.ParseError(PARTNER, fullUrl, raw, null)
                                : IntegrationHttpError.FromStatus(PARTNER, fullUrl, (int)resp.StatusCode, resp.ReasonPhrase, raw);
                            return false;
                        }

                        LastMetaCode = env.meta.code;
                        LastMetaMessage = env.meta.message;

                        if (env.meta.code != BankUtil.TCB_CODE_SUCCESS)
                        {
                            LogSystem.Error(string.Format(
                                "TCB: loi nghiep vu. url={0} reqId={1} code={2} message={3} errors={4}",
                                url, requestId, env.meta.code, env.meta.message,
                                env.meta.errors == null ? "" : JsonConvert.SerializeObject(env.meta.errors)));
                            LastError = BuildMetaError(env.meta.code, env.meta.message, env.meta.errors == null ? null : JsonConvert.SerializeObject(env.meta.errors));
                            return false;
                        }

                        if (string.IsNullOrWhiteSpace(env.data))
                        {
                            LogSystem.Error("TCB: response thanh cong nhung thieu data. url=" + url + " reqId=" + requestId);
                            LastError = new IntegrationException(ErrorSource.Partner, PARTNER, "Techcombank báo thành công nhưng phản hồi không có dữ liệu (data) - " + fullUrl);
                            return false;
                        }

                        // Verify chu ky TRUOC khi giai ma - khong co ngoai le, ke ca moi truong UAT
                        if (!TCBCrypto.Verify(env.data, env.signature, TCBUtil.OmPublicKey))
                        {
                            LogSystem.Error(string.Format(
                                "TCB: VERIFY SIGNATURE THAT BAI. url={0} reqId={1} dataLen={2}",
                                url, requestId, env.data.Length));
                            LastError = new IntegrationException(ErrorSource.Config, PARTNER,
                                "Chữ ký trên phản hồi của Techcombank không khớp khóa công khai OneMount/TCB cấu hình trên máy chủ HIS (MOS.MANAGER.TCB.PublicKeyPath)");
                            return false;
                        }

                        string plainResponse;
                        try
                        {
                            plainResponse = TCBCrypto.Decrypt(env.data, TCBUtil.HisPrivateKey);
                        }
                        catch (Exception exDecrypt)
                        {
                            Exception root = IntegrationErrorClassifier.GetRoot(exDecrypt);
                            LastError = new IntegrationException(ErrorSource.Config, PARTNER,
                                "Không giải mã được phản hồi của Techcombank bằng khóa riêng cấu hình trên máy chủ HIS (MOS.MANAGER.TCB.PrivateKeyPath không khớp public key đã đăng ký với ngân hàng): "
                                + (root != null ? root.Message : exDecrypt.Message), exDecrypt);
                            throw;
                        }
                        LogSystem.Debug("TCB response plain (reqId=" + requestId + "): " + plainResponse);
                        try
                        {
                            result = JsonConvert.DeserializeObject<TRes>(plainResponse);
                        }
                        catch (Exception exPlain)
                        {
                            //Khong dua noi dung da giai ma vao thong bao vi phan hoi lay token co chua token
                            LastError = new IntegrationException(ErrorSource.Partner, PARTNER,
                                "Dữ liệu Techcombank trả về (sau giải mã) không đúng định dạng (" + exPlain.Message + ") - " + fullUrl, exPlain);
                            throw;
                        }
                        if (result == null)
                        {
                            LastError = new IntegrationException(ErrorSource.Partner, PARTNER, "Techcombank trả về dữ liệu rỗng - " + fullUrl);
                        }
                        return result != null;
                    }
                }
            }
            catch (AggregateException exAgg)
            {
                sw.Stop();
                LogSystem.Error(string.Format("TCB: loi goi API (timeout/mang?). url={0} reqId={1} elapsed={2}ms",
                    url, requestId, sw.ElapsedMilliseconds));
                LogSystem.Error(exAgg.Flatten());
                if (LastError == null)
                {
                    LastError = calling ? IntegrationHttpError.WrapCall(exAgg, PARTNER, fullUrl) : exAgg;
                }
                return false;
            }
            catch (Exception ex)
            {
                sw.Stop();
                LogSystem.Error(string.Format("TCB: exception khi goi API. url={0} reqId={1} elapsed={2}ms",
                    url, requestId, sw.ElapsedMilliseconds));
                LogSystem.Error(ex);
                if (LastError == null)
                {
                    LastError = calling ? IntegrationHttpError.WrapCall(ex, PARTNER, fullUrl) : ex;
                }
                return false;
            }
        }

        /// <summary>vCong 62522: phan hoi khong phai JSON (trang chan Cloudflare/WAF, proxy, sai BaseURI...).</summary>
        private static IntegrationException BuildInfraError(string fullUrl, HttpResponseMessage resp, string raw)
        {
            int httpCode = (int)resp.StatusCode;
            bool isCloudflare = !string.IsNullOrEmpty(raw) && raw.IndexOf("Cloudflare", StringComparison.OrdinalIgnoreCase) >= 0;
            if (httpCode == 403 && isCloudflare)
            {
                //Khong gan StatusCode de khong bi coi la sai tai khoan/mat khau khi lay token
                return new IntegrationException(ErrorSource.Config, PARTNER,
                    "Techcombank (Cloudflare) chặn truy cập (mã 403, " + fullUrl + "): IP public đường ra của máy chủ HIS chưa được OneMount/TCB đưa vào danh sách cho phép (whitelist). IT bệnh viện gửi IP public của máy chủ cho ngân hàng để mở");
            }
            if (resp.IsSuccessStatusCode)
            {
                return new IntegrationException(ErrorSource.Config, PARTNER,
                    "Phản hồi từ " + fullUrl + " không phải dữ liệu của cổng thanh toán Techcombank: kiểm tra MOS.MANAGER.TCB.BaseURI, proxy của máy chủ HIS. Nội dung: " + IntegrationErrorMessage.Shorten(raw));
            }
            return IntegrationHttpError.FromStatus(PARTNER, fullUrl, httpCode, resp.ReasonPhrase, raw);
        }

        /// <summary>vCong 62522: TCB tra ma loi nghiep vu (meta.code). Loi chu ky/ma hoa/xac thuc → cau hinh tai vien; con lai → phia ngan hang.</summary>
        private static IntegrationException BuildMetaError(int code, string message, string errors)
        {
            string text = string.Format("Techcombank trả về mã {0}: {1}{2}", code, message, string.IsNullOrWhiteSpace(errors) ? "" : " " + errors);
            switch (code)
            {
                case BankUtil.TCB_CODE_SIGNATURE_INVALID:
                case BankUtil.TCB_CODE_VERIFY_SIGN_FAILED:
                case BankUtil.TCB_CODE_DECRYPT_FAILED:
                    return new IntegrationException(ErrorSource.Config, PARTNER,
                        text + ". Ngân hàng không xác thực/giải mã được dữ liệu HIS gửi: cặp khóa cấu hình (MOS.MANAGER.TCB.PrivateKeyPath, MOS.MANAGER.TCB.PublicKeyPath) không khớp khóa đã đăng ký với ngân hàng");
                case BankUtil.TCB_CODE_UNAUTHORIZED:
                    return new IntegrationException(ErrorSource.Config, PARTNER,
                        text + ". Kiểm tra MOS.MANAGER.TCB.ClientId, ClientSecret, Audience trong web.config của MOS");
                default:
                    return new IntegrationException(ErrorSource.Partner, PARTNER, text);
            }
        }

        #endregion
    }
}
