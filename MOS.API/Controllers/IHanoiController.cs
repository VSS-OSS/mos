using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Config;
using MOS.MANAGER.IHanoi;
using MOS.TDO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;

namespace MOS.API.Controllers
{
    /// <summary>
    /// API cho truc dat lich kham iHanoi - DLK Gateway goi (vCong 62017). Route web_api/... khai bao o WebApiConfig.
    /// Khong dung TokenCode HIS: Gateway lay token qua web_api/token/take, gui lai bang header
    /// Authorization: Bearer hoac truong access_token trong body. Danh sach IP: Web.config MOS.IHANOI.AllowedIps.
    /// JSON giu nguyen ten property nhu dac ta Swagger (khong camelCase).
    /// Luu y: khong dat 'using System.Web.Mvc' trong file nay - [AllowAnonymous] se bind sang MVC.
    /// </summary>
    [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
    public class IHanoiController : ApiController
    {
        private const string SERVER_ERROR_MESSAGE = "Lỗi hệ thống HIS, vui lòng thử lại sau";

        [HttpPost]
        [ActionName("TokenTake")]
        [AllowAnonymous]
        public HttpResponseMessage TokenTake([FromBody]IHanoiTokenRequestTDO data)
        {
            string ip = this.GetClientIp();
            if (!this.IsAllowedIp(ip))
            {
                LogSystem.Warn("IHanoi: tu choi token/take tu IP " + ip);
                return this.Json(new IHanoiResultTDO<object> { ResultMessage = "Địa chỉ IP chưa được đăng ký với HIS" });
            }
            try
            {
                return this.Json(new IHanoiManager(new CommonParam()).TakeToken(data));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return this.Json(new IHanoiResultTDO<object> { ResultMessage = SERVER_ERROR_MESSAGE });
            }
        }

        [HttpGet]
        [ActionName("Ping")]
        [AllowAnonymous]
        public HttpResponseMessage Ping()
        {
            string ip = this.GetClientIp();
            if (!this.IsAllowedIp(ip))
            {
                LogSystem.Warn("IHanoi: tu choi ping tu IP " + ip);
                return this.Json(new IHanoiPingTDO { status = 1, message = "Địa chỉ IP chưa được đăng ký với HIS", TenBenhVien = HisIHanoiCFG.HOSPITAL_NAME });
            }
            return this.Json(new IHanoiManager(new CommonParam()).Ping());
        }

        [HttpPost]
        [ActionName("GetDanhMucTongHop")]
        [AllowAnonymous]
        public HttpResponseMessage GetDanhMucTongHop([FromBody]IHanoiDanhMucTongHopRequestTDO data)
        {
            return this.Execute("GetDanhMucTongHop", data, m => m.GetDanhMucTongHop(data));
        }

        [HttpPost]
        [ActionName("GetDichVuKham")]
        [AllowAnonymous]
        public HttpResponseMessage GetDichVuKham([FromBody]IHanoiTokenOnlyTDO data)
        {
            return this.Execute("GetDichVuKham", data, m => m.GetDichVuKham());
        }

        [HttpPost]
        [ActionName("GetPhongKham")]
        [AllowAnonymous]
        public HttpResponseMessage GetPhongKham([FromBody]IHanoiPhongKhamRequestTDO data)
        {
            return this.Execute("GetPhongKham", data, m => m.GetPhongKham(data));
        }

        [HttpPost]
        [ActionName("GetNgayNghi")]
        [AllowAnonymous]
        public HttpResponseMessage GetNgayNghi([FromBody]IHanoiNgayNghiRequestTDO data)
        {
            return this.Execute("GetNgayNghi", data, m => m.GetNgayNghi(data));
        }

        [HttpPost]
        [ActionName("GetGioKham")]
        [AllowAnonymous]
        public HttpResponseMessage GetGioKham([FromBody]IHanoiGioKhamRequestTDO data)
        {
            return this.Execute("GetGioKham", data, m => m.GetGioKham(data));
        }

        [HttpPost]
        [ActionName("DatLichHen")]
        [AllowAnonymous]
        public HttpResponseMessage DatLichHen([FromBody]IHanoiDatLichHenRequestTDO data)
        {
            return this.Execute("DatLichHen", data, m => m.DatLichHen(data));
        }

        [HttpPost]
        [ActionName("HuyLichHen")]
        [AllowAnonymous]
        public HttpResponseMessage HuyLichHen([FromBody]IHanoiHuyLichHenRequestTDO data)
        {
            return this.Execute("HuyLichHen", data, m => m.HuyLichHen(data));
        }

        [HttpPost]
        [ActionName("GetSTTDangKham")]
        [AllowAnonymous]
        public HttpResponseMessage GetSTTDangKham([FromBody]IHanoiTokenOnlyTDO data)
        {
            return this.Execute("GetSTTDangKham", data, m => m.GetSTTDangKham());
        }

        /// <summary>
        /// Khung chung cho cac API web_api/lichhen/...: kiem IP, kiem token, bat loi he thong.
        /// </summary>
        private HttpResponseMessage Execute<T>(string action, IHanoiTokenOnlyTDO body, Func<IHanoiManager, T> func)
        {
            string ip = this.GetClientIp();
            string message = null;
            if (!this.IsAllowedIp(ip))
            {
                message = "Địa chỉ IP chưa được đăng ký với HIS";
            }
            else if (!new IHanoiManager(new CommonParam()).IsValidToken(this.GetToken(body)))
            {
                message = "Token không hợp lệ hoặc đã hết hạn";
            }
            if (message != null)
            {
                LogSystem.Warn("IHanoi: tu choi " + action + " tu IP " + ip + " (" + message + ")");
                return this.Json(new IHanoiResultTDO<object> { ResultMessage = message });
            }
            try
            {
                return this.Json(func(new IHanoiManager(new CommonParam())));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return this.Json(new IHanoiResultTDO<object> { ResultMessage = SERVER_ERROR_MESSAGE });
            }
        }

        /// <summary>Uu tien header Authorization: Bearer, khong co thi lay access_token trong body.</summary>
        private string GetToken(IHanoiTokenOnlyTDO body)
        {
            if (this.Request.Headers.Authorization != null
                && "Bearer".Equals(this.Request.Headers.Authorization.Scheme, StringComparison.OrdinalIgnoreCase)
                && !String.IsNullOrWhiteSpace(this.Request.Headers.Authorization.Parameter))
            {
                return this.Request.Headers.Authorization.Parameter.Trim();
            }
            return body != null ? body.access_token : null;
        }

        private bool IsAllowedIp(string ip)
        {
            List<string> ips = HisIHanoiCFG.ALLOWED_IPS;
            return ips.Count == 0 || (ip != null && ips.Contains(ip));
        }

        /// <summary>IP ket noi truc tiep toi IIS (khong tin header X-Forwarded-For).</summary>
        private string GetClientIp()
        {
            try
            {
                object ctx;
                if (this.Request.Properties.TryGetValue("MS_HttpContext", out ctx) && ctx is HttpContextWrapper)
                {
                    string ip = ((HttpContextWrapper)ctx).Request.UserHostAddress;
                    if (ip != null && ip.StartsWith("::ffff:", StringComparison.OrdinalIgnoreCase))
                    {
                        ip = ip.Substring(7);
                    }
                    return ip;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
            return null;
        }

        private HttpResponseMessage Json(object body)
        {
            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
            response.Content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
            return response;
        }
    }
}
