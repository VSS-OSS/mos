using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Pacs.PacsProcessor.PacsCarestream
{
    /// <summary>
    /// HIS tu sinh link xem anh cua Vue Motion, theo tai lieu "HD HIS LAY LINK TICH HOP PACS".
    ///
    /// Dung lam DU PHONG cho luong chinh: binh thuong PACS goi /api/studycompleted day link sang HIS
    /// va HIS luu tai HIS_SERE_SERV_EXT.JSON_FORM_ID. Khi chua co link do (PACS chua goi, link hong...)
    /// thi sinh link tai day.
    ///
    /// Cach lam: POST chuoi truy van sang API EncryptQSSecure, PACS tra ve mot token da ma hoa
    /// (credential duoc nhung ben trong nho embed_cred=1), roi ghep thanh {base}/portal/?urltoken={token}.
    ///
    /// LUU Y BAO MAT: chuoi truy van chua mat khau dang ro => TUYET DOI khong ghi ra log.
    /// </summary>
    class CarestreamViewerLink : BusinessBase
    {
        private const int TIMEOUT_MS = 30000;
        private const string VIEWER_PATH = "/portal/?urltoken=";

        /// <summary>
        /// Duong dan API ma hoa chuoi truy van cua Vue Motion, theo tai lieu
        /// "HD HIS LAY LINK TICH HOP PACS". Day la API noi bo cua san pham Carestream,
        /// khong thay doi theo tung benh vien nen de hang so thay vi dua ra cau hinh.
        /// embed_cred=1: nhung credential vao token de link mo duoc ma khong can dang nhap.
        /// </summary>
        private const string ENCRYPT_PATH = "/portal/CSPublicQueryService/CSPublicQueryService.svc/json/EncryptQSSecure?embed_cred=1";

        /// <summary>
        /// Tham so giao dien cua Vue Motion theo tai lieu tich hop:
        /// an thanh cong cu tren va an panel lich su o canh, de nhung gon trong HIS.
        /// </summary>
        private const string HIDE_TOP = "all";
        private const string HIDE_SIDES = "history";

        /// <summary>
        /// vCong 62522: cau nghiep vu khi khong sinh duoc link. Noi "link moi" vi ben goi
        /// (HisSereServGetLinkResult) con dung link PACS da day sang truoc do neu co.
        /// </summary>
        private const string HEADLINE = "Không sinh được link xem ảnh mới từ PACS Carestream";

        internal CarestreamViewerLink()
            : base()
        {
        }

        internal CarestreamViewerLink(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Sinh link xem anh cua MOT ca chup. Tra ve null neu khong sinh duoc.
        /// </summary>
        internal string GetLinkBySereServ(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ)
        {
            if (sereServ == null)
            {
                return null;
            }
            //accession_number chinh la MaChiDinh da gui sang PACS o /api/neworder
            return this.GetLink(this.MakePatientCode(treatment, serviceReq), CarestreamMapper.MakeOrderCode(sereServ));
        }

        /// <summary>
        /// Sinh link xem TAT CA ca chup cua mot benh nhan (bo accession_number).
        /// </summary>
        internal string GetLinkByPatient(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq)
        {
            return this.GetLink(this.MakePatientCode(treatment, serviceReq), null);
        }

        private string GetLink(string patientId, string accessionNumber)
        {
            try
            {
                CarestreamInfo cfg = PacsCFG.CARESTREAM_INFO;
                if (cfg == null || !cfg.IsViewerValid())
                {
                    LogSystem.Warn("Chua cau hinh tai khoan xem anh PACS Carestream (ViewerUserName/ViewerPassword)");
                    return null;
                }

                if (String.IsNullOrWhiteSpace(patientId))
                {
                    LogSystem.Warn("Khong xac dinh duoc ma benh nhan de sinh link xem anh PACS");
                    return null;
                }

                string token = this.RequestToken(cfg, patientId, accessionNumber);
                if (String.IsNullOrWhiteSpace(token))
                {
                    return null;
                }

                //Token PACS tra ve DA duoc URL-encode san => ghep nguyen van, khong encode lai
                return cfg.GetViewerBaseUrl().TrimEnd('/') + VIEWER_PATH + token.Trim();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.ReportError(ex);
                return null;
            }
        }

        /// <summary>
        /// vCong 62522: dua ly do (da gan nguon loi) vao param tra ve may tram.
        /// Chi bao khi DA cau hinh tai khoan xem anh ma goi PACS that bai; thieu cau hinh la cach dung hop le
        /// (chi dung link PACS day sang) nen chi ghi log.
        /// </summary>
        private void ReportError(Exception error)
        {
            IntegrationErrorUtil.Add(param, IntegrationErrorMessage.FromException(error, CarestreamApiClient.PARTNER, null, HEADLINE));
        }

        /// <summary>
        /// Goi API EncryptQSSecure lay token. Khong ghi chuoi truy van ra log vi co chua mat khau.
        /// </summary>
        private string RequestToken(CarestreamInfo cfg, string patientId, string accessionNumber)
        {
            string url = cfg.GetViewerBaseUrl().TrimEnd('/') + ENCRYPT_PATH;
            try
            {
                //Server PACS dung HTTPS yeu cau TLS 1.2
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                string body = JsonConvert.SerializeObject(new { UserName = cfg.ViewerUserName, Password = cfg.ViewerPassword, QueryString = this.MakeQueryString(cfg, patientId, accessionNumber) });
                LogSystem.Warn(String.Format("Carestream PACS url: {0}", url));
                //vCong 62522: KHONG log body vi chua mat khau tai khoan xem anh (ca truong Password lan QueryString)
                LogSystem.Warn(String.Format("Carestream PACS patient_id: {0}, accession_number: {1}", patientId, accessionNumber));
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromMilliseconds(TIMEOUT_MS);
                    using (StringContent content = new StringContent(body, Encoding.UTF8, "application/json"))
                    {
                        //Task.Run de tach khoi SynchronizationContext cua ASP.NET (ham nay goi tu API)
                        HttpResponseMessage response = Task.Run(() => client.PostAsync(url, content)).GetAwaiter().GetResult();
                        string raw = Task.Run(() => response.Content.ReadAsStringAsync()).GetAwaiter().GetResult();

                        if (response.StatusCode != HttpStatusCode.OK)
                        {
                            LogSystem.Warn(String.Format("Sinh link xem anh PACS that bai. HTTP {0}. patient_id: {1}, accession_number: {2}",
                                (int)response.StatusCode, patientId, accessionNumber));
                            //vCong 62522: 401/403 = tai khoan xem anh sai, 404 = sai dia chi, 5xx = PACS loi.
                            //Phong truong hop trang loi lap lai chuoi truy van (co mat khau) thi khong dua body len man hinh.
                            string safeBody = !String.IsNullOrEmpty(raw) && raw.Contains(cfg.ViewerPassword.Trim()) ? null : raw;
                            this.ReportError(IntegrationHttpError.FromStatus(CarestreamApiClient.PARTNER, url, (int)response.StatusCode, response.ReasonPhrase, safeBody));
                            return null;
                        }

                        string token = this.ParseToken(raw);
                        if (String.IsNullOrWhiteSpace(token))
                        {
                            this.ReportError(new IntegrationException(ErrorSource.Partner, CarestreamApiClient.PARTNER,
                                String.Format("PACS Carestream ({0}) trả về HTTP 200 nhưng không có mã link xem ảnh (urltoken)", url)));
                        }
                        return token;
                    }
                }
            }
            catch (Exception ex)
            {
                //khong log body vi chua mat khau
                LogSystem.Error("Loi goi API sinh link xem anh PACS: " + url, ex);
                this.ReportError(IntegrationHttpError.WrapCall(ex, CarestreamApiClient.PARTNER, url));
                return null;
            }
        }

        /// <summary>
        /// Tai lieu tich hop khong noi ro dinh dang tra ve. Nhan ca chuoi thuan lan JSON boc chuoi.
        /// </summary>
        private string ParseToken(string raw)
        {
            if (String.IsNullOrWhiteSpace(raw))
            {
                LogSystem.Warn("API sinh link xem anh PACS tra ve rong");
                return null;
            }

            string token = raw.Trim();
            try
            {
                if (token.StartsWith("{") || token.StartsWith("\""))
                {
                    object parsed = JsonConvert.DeserializeObject(token);
                    Newtonsoft.Json.Linq.JValue value = parsed as Newtonsoft.Json.Linq.JValue;
                    if (value != null)
                    {
                        token = value.ToString();
                    }
                    else
                    {
                        Newtonsoft.Json.Linq.JObject obj = parsed as Newtonsoft.Json.Linq.JObject;
                        if (obj != null)
                        {
                            //lay gia tri chuoi dau tien trong object
                            Newtonsoft.Json.Linq.JProperty first = obj.Properties().FirstOrDefault();
                            if (first != null)
                            {
                                token = first.Value.ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }

            token = token.Trim().Trim('"');
            return !String.IsNullOrWhiteSpace(token) ? token : null;
        }

        /// <summary>
        /// Chuoi truy van theo dung mau trong tai lieu tich hop.
        /// Trim moi tham so: vi du trong tai lieu co khoang trang thua va dau &amp;&amp; du.
        /// </summary>
        private string MakeQueryString(CarestreamInfo cfg, string patientId, string accessionNumber)
        {
            StringBuilder query = new StringBuilder();
            query.Append("user_name=").Append(cfg.ViewerUserName.Trim());
            query.Append("&password=").Append(cfg.ViewerPassword.Trim());
            query.Append("&patient_id=").Append(patientId.Trim());

            if (!String.IsNullOrWhiteSpace(accessionNumber))
            {
                query.Append("&accession_number=").Append(accessionNumber.Trim());
            }

            query.Append("&hide_top=").Append(HIDE_TOP);
            query.Append("&hide_sides=").Append(HIDE_SIDES);
            return query.ToString();
        }

        /// <summary>
        /// Ma benh nhan gui sang PACS - phai trung voi ma da gui o /api/neworder
        /// </summary>
        private string MakePatientCode(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq)
        {
            string code = treatment != null && !String.IsNullOrWhiteSpace(treatment.TDL_PATIENT_CODE)
                ? treatment.TDL_PATIENT_CODE
                : (serviceReq != null ? serviceReq.TDL_PATIENT_CODE : null);

            if (String.IsNullOrWhiteSpace(code))
            {
                return null;
            }

            string prefix = PacsCFG.PATIENT_CODE_PREFIX;
            return !String.IsNullOrWhiteSpace(prefix) ? prefix + code : code;
        }
    }
}
