using Inventec.Common.Logging;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.TDO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Pacs.PacsProcessor.PacsCarestream
{
    /// <summary>
    /// Ket qua mot lan goi API PACS Carestream.
    /// </summary>
    internal class CarestreamApiResult
    {
        internal int HttpStatus { get; set; }
        internal PacsCarestreamResponseTDO Response { get; set; }
        internal string RawBody { get; set; }
        /// <summary>Loi mang / timeout - khong nhan duoc phan hoi tu PACS</summary>
        internal bool IsConnectionError { get; set; }

        /// <summary>vCong 62522: dia chi da goi (khong chua token/mat khau), dung trong thong bao loi</summary>
        internal string Url { get; set; }

        /// <summary>
        /// vCong 62522: loi da gan nguon khi khong goi duoc API nghiep vu
        /// (mat ket noi, lay token that bai, thieu cau hinh). Null neu PACS da phan hoi.
        /// </summary>
        internal Exception Error { get; set; }

        /// <summary>
        /// vCong 62522: lỗi đã gắn nguồn của lần gọi không thành công, để dựng thông báo cho người dùng / log.
        /// </summary>
        internal Exception ToError()
        {
            IntegrationPartner partner = CarestreamApiClient.PARTNER;
            if (this.Error != null)
            {
                return this.Error;
            }
            if (this.IsConnectionError)
            {
                return IntegrationHttpError.NoResponse(partner, "gọi " + this.Url);
            }
            if (this.HttpStatus != (int)HttpStatusCode.OK && this.HttpStatus != (int)HttpStatusCode.Created)
            {
                string body = this.Response != null && this.Response.error != null ? this.Response.GetErrorMessage() : this.RawBody;
                return IntegrationHttpError.FromStatus(partner, this.Url, this.HttpStatus, null, body);
            }
            if (this.Response != null && this.Response.error != null)
            {
                return new IntegrationException(ErrorSource.Partner, partner, String.Format("{0} báo lỗi ({1}): {2}",
                    IntegrationErrorMessage.GetName(partner), this.Url, this.Response.GetErrorMessage()));
            }
            return new IntegrationException(ErrorSource.Partner, partner, String.Format("{0} báo xử lý không thành công ({1}): {2}",
                IntegrationErrorMessage.GetName(partner), this.Url, Cut(this.RawBody, 500)));
        }

        /// <summary>
        /// PACS da nhan va xu ly thanh cong.
        /// </summary>
        internal bool IsSuccess()
        {
            if (this.IsConnectionError)
            {
                return false;
            }
            if (this.HttpStatus != (int)HttpStatusCode.OK && this.HttpStatus != (int)HttpStatusCode.Created)
            {
                return false;
            }
            //PACS tra 200 nhung body khong doc duoc -> van coi la thanh cong, chi canh bao.
            //Neu doc duoc thi phai co success va Status = "true".
            if (this.Response == null)
            {
                return true;
            }
            if (this.Response.error != null)
            {
                return false;
            }
            if (this.Response.success == null || this.Response.success.Count == 0)
            {
                return true;
            }
            return this.Response.IsSuccess();
        }

        /// <summary>
        /// Loi do du lieu HIS gui sai - gui lai bao nhieu lan cung that bai, phai sua du lieu.
        /// </summary>
        internal bool IsBadRequest()
        {
            return this.HttpStatus == (int)HttpStatusCode.BadRequest;
        }

        /// <summary>
        /// Mo ta ngan gon de ghi log / EventLog
        /// </summary>
        internal string Describe()
        {
            if (this.IsConnectionError)
            {
                return "Khong ket noi duoc PACS";
            }
            string detail = this.Response != null && this.Response.error != null
                ? this.Response.GetErrorMessage()
                : Cut(this.RawBody, 500);
            return String.Format("HTTP {0}. {1}", this.HttpStatus, detail);
        }

        private static string Cut(string value, int max)
        {
            if (String.IsNullOrEmpty(value)) return "";
            return value.Length <= max ? value : value.Substring(0, max);
        }
    }

    /// <summary>
    /// Goi cac API cua PACS Carestream: /api/risAuth, /api/neworder, /api/newreport.
    /// Tu dinh kem Bearer token va tu xac thuc lai dung 01 lan khi gap 401 (theo khuyen nghi tai lieu tich hop).
    /// </summary>
    internal class CarestreamApiClient
    {
        internal const string PATH_AUTH = "/api/risAuth";
        internal const string PATH_NEW_ORDER = "/api/neworder";
        internal const string PATH_NEW_REPORT = "/api/newreport";

        /// <summary>Thoi gian cho toi da moi lan goi PACS</summary>
        private const int TIMEOUT_MS = 30000;

        internal static readonly IntegrationPartner PARTNER = IntegrationPartner.Pacs("PACS Carestream");

        /// <summary>
        /// vCong 62522: ly do lan lay token gan nhat that bai tren LUONG HIEN TAI (da gan nguon loi).
        /// CarestreamTokenStore.Get tra null thi luong nay vua goi RequestToken (hoac thieu cau hinh).
        /// </summary>
        [ThreadStatic]
        private static Exception lastTokenError;

        static CarestreamApiClient()
        {
            //Server PACS dung HTTPS yeu cau TLS 1.2; bat them cac giao thuc TLS de tranh loi
            //"Could not create SSL/TLS secure channel" tren .NET Framework.
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Goi API xac thuc lay access_token. Tra ve null neu that bai.
        /// TUYET DOI khong ghi UserName/Password ra log.
        /// </summary>
        internal static string RequestToken(CarestreamInfo cfg)
        {
            lastTokenError = null;
            string authUrl = BuildUrl(cfg != null ? cfg.ApiBaseUrl : null, PATH_AUTH);
            try
            {
                PacsCarestreamAuthTDO request = new PacsCarestreamAuthTDO();
                request.UserName = cfg.UserName;
                request.Password = cfg.Password;

                CarestreamApiResult result = Execute(cfg, PATH_AUTH, request, null, null);
                if (result.IsConnectionError)
                {
                    LogSystem.Warn("Khong ket noi duoc API xac thuc PACS Carestream");
                    lastTokenError = result.ToError();
                    return null;
                }

                if (result.HttpStatus != (int)HttpStatusCode.OK)
                {
                    LogSystem.Warn(String.Format("Xac thuc PACS Carestream that bai. HTTP {0}", result.HttpStatus));
                    //phong truong hop PACS lap lai mat khau trong phan hoi loi
                    string safeBody = !String.IsNullOrEmpty(result.RawBody) && !String.IsNullOrEmpty(cfg.Password) && result.RawBody.Contains(cfg.Password) ? null : result.RawBody;
                    lastTokenError = MakeLoginError(authUrl, result.HttpStatus, safeBody);
                    return null;
                }

                PacsCarestreamAuthResultTDO auth = ParseAuth(result.RawBody);
                if (auth == null || !auth.HasToken())
                {
                    LogSystem.Warn("Xac thuc PACS Carestream khong tra ve access_token");
                    //khong dua nguyen van body len man hinh: neu PACS doi cau truc thi body co the chua token
                    lastTokenError = auth == null
                        ? (Exception)new IntegrationException(ErrorSource.Partner, PARTNER, String.Format("{0} ({1}) trả về dữ liệu xác thực không đọc được (không phải JSON đúng cấu trúc)", IntegrationErrorMessage.GetName(PARTNER), authUrl))
                        : MakeLoginError(authUrl, result.HttpStatus, String.Format("Mã {0}: {1}", auth.statusCode, auth.message));
                    return null;
                }

                return auth.result.access_token;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                lastTokenError = IntegrationHttpError.WrapCall(ex, PARTNER, authUrl);
                return null;
            }
        }

        /// <summary>
        /// vCong 62522: đăng nhập /api/risAuth bị từ chối → tài khoản cấu hình tại viện (trừ lỗi gián đoạn 408/5xx của PACS).
        /// Không đưa tài khoản/mật khẩu vào thông báo.
        /// </summary>
        private static Exception MakeLoginError(string authUrl, int httpStatus, string detail)
        {
            if (httpStatus != (int)HttpStatusCode.OK && httpStatus != 400 && httpStatus != 401 && httpStatus != 403)
            {
                return IntegrationHttpError.FromStatus(PARTNER, authUrl, httpStatus, null, detail);
            }
            return new IntegrationException(ErrorSource.Config, PARTNER, httpStatus, String.Format(
                "Đăng nhập {0} thất bại (HTTP {1}, {2}): kiểm tra UserName/Password trong khóa cấu hình MOS.PACS.CARESTREAM_CONNECT_INFO; nếu đã đúng thì liên hệ nhà cung cấp {0}{3}",
                IntegrationErrorMessage.GetName(PARTNER), httpStatus, authUrl,
                String.IsNullOrWhiteSpace(detail) ? "" : ". Phản hồi: " + IntegrationErrorMessage.Shorten(detail)));
        }

        /// <summary>
        /// vCong 62522: lý do CarestreamTokenStore.Get trả null trên luồng hiện tại.
        /// </summary>
        private static Exception TakeTokenError(CarestreamInfo cfg)
        {
            if (cfg == null || !cfg.IsValid())
            {
                return new IntegrationException(ErrorSource.Config, PARTNER,
                    "Thiếu thông tin kết nối PACS Carestream: khai báo ApiBaseUrl, UserName, Password trong khóa cấu hình MOS.PACS.CARESTREAM_CONNECT_INFO");
            }
            Exception err = lastTokenError;
            return err != null ? err : IntegrationHttpError.NoResponse(PARTNER, "lấy mã xác thực (" + BuildUrl(cfg.ApiBaseUrl, PATH_AUTH) + ")");
        }

        /// <summary>
        /// Goi API nghiep vu kem Bearer token. Gap 401 thi xac thuc lai va thu lai dung 01 lan.
        /// </summary>
        /// <param name="bodyLogSafe">
        /// Chuoi mo ta du lieu gui, dung de ghi log. Truyen null neu du lieu chua noi dung nhay cam
        /// (vi du KQ_Base64) de khong ghi ra log.
        /// </param>
        internal static CarestreamApiResult Post(CarestreamInfo cfg, string path, object body, string bodyLogSafe)
        {
            string token = CarestreamTokenStore.Get(cfg);
            if (String.IsNullOrWhiteSpace(token))
            {
                //khong lay duoc token -> coi nhu loi ket noi de tien trinh gui lai o nhip sau
                //vCong 62522: kem ly do lay token that bai (dang nhap / ket noi / cau hinh)
                return new CarestreamApiResult() { IsConnectionError = true, Url = BuildUrl(cfg != null ? cfg.ApiBaseUrl : null, path), Error = TakeTokenError(cfg) };
            }

            CarestreamApiResult result = Execute(cfg, path, body, token, bodyLogSafe);

            if (result.HttpStatus == (int)HttpStatusCode.Unauthorized)
            {
                LogSystem.Warn("PACS Carestream tra ve 401, xac thuc lai va thu lai 01 lan. Path: " + path);
                CarestreamTokenStore.Clear();

                token = CarestreamTokenStore.Get(cfg, true);
                if (String.IsNullOrWhiteSpace(token))
                {
                    return new CarestreamApiResult() { IsConnectionError = true, Url = BuildUrl(cfg != null ? cfg.ApiBaseUrl : null, path), Error = TakeTokenError(cfg) };
                }
                result = Execute(cfg, path, body, token, bodyLogSafe);
            }

            if (result.HttpStatus == 429)
            {
                //goi qua nhieu - bo qua nhip nay, tien trinh se gui lai o nhip sau
                LogSystem.Warn("PACS Carestream tra ve 429 (goi qua nhieu). Path: " + path);
            }

            return result;
        }

        private static CarestreamApiResult Execute(CarestreamInfo cfg, string path, object body, string token, string bodyLogSafe)
        {
            CarestreamApiResult result = new CarestreamApiResult();
            string url = BuildUrl(cfg.ApiBaseUrl, path);
            result.Url = url;
            try
            {
                string json = JsonConvert.SerializeObject(body);

                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromMilliseconds(TIMEOUT_MS);
                    if (!String.IsNullOrWhiteSpace(token))
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    }

                    using (StringContent content = new StringContent(json, Encoding.UTF8, "application/json"))
                    {
                        //Task.Run de tach khoi SynchronizationContext cua ASP.NET:
                        //ham nay duoc goi ca tu tien trinh nen lan tu API (UpdatePatientInfo).
                        HttpResponseMessage response = Task.Run(() => client.PostAsync(url, content)).GetAwaiter().GetResult();

                        result.HttpStatus = (int)response.StatusCode;
                        result.RawBody = Task.Run(() => response.Content.ReadAsStringAsync()).GetAwaiter().GetResult();
                        result.Response = ParseResponse(result.RawBody);
                    }
                }

                if (!String.IsNullOrWhiteSpace(bodyLogSafe))
                {
                    LogSystem.Debug(String.Format("PACS Carestream {0}. Gui: {1}. Nhan: HTTP {2} {3}",
                        path, bodyLogSafe, result.HttpStatus, result.RawBody));
                }
            }
            catch (Exception ex)
            {
                //khong log json vi co the chua Password (risAuth) hoac KQ_Base64 (newreport)
                LogSystem.Error("Loi goi PACS Carestream: " + url, ex);
                result.IsConnectionError = true;
                //vCong 62522: giu ly do (timeout, DNS, SSL...) de bao dung nguon loi
                result.Error = IntegrationHttpError.WrapCall(ex, PARTNER, url);
            }
            return result;
        }

        private static PacsCarestreamResponseTDO ParseResponse(string rawBody)
        {
            if (String.IsNullOrWhiteSpace(rawBody))
            {
                return null;
            }
            try
            {
                return JsonConvert.DeserializeObject<PacsCarestreamResponseTDO>(rawBody);
            }
            catch (Exception)
            {
                //PACS co the tra ve chuoi khong phai JSON (vi du trang loi cua web server)
                return null;
            }
        }

        private static PacsCarestreamAuthResultTDO ParseAuth(string rawBody)
        {
            if (String.IsNullOrWhiteSpace(rawBody))
            {
                return null;
            }
            try
            {
                return JsonConvert.DeserializeObject<PacsCarestreamAuthResultTDO>(rawBody);
            }
            catch (Exception ex)
            {
                LogSystem.Error("Khong doc duoc ket qua xac thuc PACS Carestream", ex);
                return null;
            }
        }

        private static string BuildUrl(string baseUrl, string path)
        {
            string root = (baseUrl ?? "").TrimEnd('/');
            string sub = (path ?? "").StartsWith("/") ? path : "/" + path;
            return root + sub;
        }
    }
}
