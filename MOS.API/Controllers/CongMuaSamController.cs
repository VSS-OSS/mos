using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Config;
using MOS.MANAGER.CongMuaSam;
using MOS.SDO;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;

namespace MOS.API.Controllers
{
    /// <summary>
    /// API cho Cong mua sam goi (vCong 58605, Tai lieu API tich hop HIS v0.3).
    /// Khong dung TokenCode: xac thuc bang header X-API-Key (Web.config MOS.CONG_MUA_SAM.InboundApiKeys)
    /// va danh sach IP (MOS.CONG_MUA_SAM.AllowedIps). Chua cau hinh khoa: tu choi moi yeu cau.
    /// Luu y: khong dat 'using System.Web.Mvc' trong file nay - [AllowAnonymous] se bind sang MVC.
    /// </summary>
    [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
    public class CongMuaSamController : ApiController
    {
        private const string API_KEY_HEADER = "X-API-Key";
        private const string SERVER_ERROR_MESSAGE = "Lỗi hệ thống HIS, vui lòng thử lại sau";

        private static readonly JsonSerializerSettings JSON_SETTINGS = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            NullValueHandling = NullValueHandling.Ignore,
            Converters = new List<JsonConverter> { new CmsDecimalConverter() }
        };

        [HttpPost]
        [ActionName("warehouses")]
        [AllowAnonymous]
        public HttpResponseMessage Warehouses([FromBody]CmsWarehouseFilter filter)
        {
            return this.Execute("warehouses", () => new CongMuaSamManager(new CommonParam()).GetWarehouses(filter));
        }

        [HttpPost]
        [ActionName("users")]
        [AllowAnonymous]
        public HttpResponseMessage Users([FromBody]CmsUserFilter filter)
        {
            return this.Execute("users", () => new CongMuaSamManager(new CommonParam()).GetUsers(filter));
        }

        [HttpPost]
        [ActionName("materials")]
        [AllowAnonymous]
        public HttpResponseMessage Materials([FromBody]CmsMaterialFilter filter)
        {
            return this.Execute("materials", () => new CongMuaSamManager(new CommonParam()).GetMaterials(filter));
        }

        [HttpPost]
        [ActionName("warehouse-receipts")]
        [AllowAnonymous]
        public HttpResponseMessage WarehouseReceipts([FromBody]CmsReceiptFilter filter)
        {
            return this.Execute("warehouse-receipts", () => new CongMuaSamManager(new CommonParam()).GetReceipts(filter));
        }

        [HttpPost]
        [ActionName("bid-items")]
        [AllowAnonymous]
        public HttpResponseMessage BidItems([FromBody]CmsBidItemFilter filter)
        {
            return this.Execute("bid-items", () => new CongMuaSamManager(new CommonParam()).GetBidItems(filter));
        }

        [HttpPost]
        [ActionName("stock")]
        [AllowAnonymous]
        public HttpResponseMessage Stock([FromBody]CmsStockFilter filter)
        {
            return this.Execute("stock", () => new CongMuaSamManager(new CommonParam()).GetStock(filter));
        }

        [HttpPost]
        [ActionName("stock-movements")]
        [AllowAnonymous]
        public HttpResponseMessage StockMovements([FromBody]CmsStockMovementFilter filter)
        {
            return this.Execute("stock-movements", () => new CongMuaSamManager(new CommonParam()).GetStockMovements(filter));
        }

        private HttpResponseMessage Execute<T>(string action, Func<CmsResult<T>> func)
        {
            string ip = this.GetClientIp();
            HttpStatusCode code;
            string message;
            if (!this.IsAuthorized(ip, out code, out message))
            {
                LogSystem.Warn("CongMuaSam: tu choi " + action + " tu IP " + ip + " (" + (int)code + ")");
                return this.Json(code, new CmsResult<T> { Success = false, Message = message });
            }
            try
            {
                return this.Json(HttpStatusCode.OK, func());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return this.Json(HttpStatusCode.InternalServerError, new CmsResult<T> { Success = false, Message = SERVER_ERROR_MESSAGE });
            }
        }

        private bool IsAuthorized(string ip, out HttpStatusCode code, out string message)
        {
            List<string> keys = HisCongMuaSamCFG.INBOUND_API_KEYS;
            IEnumerable<string> values;
            string key = this.Request.Headers.TryGetValues(API_KEY_HEADER, out values) && values != null ? values.FirstOrDefault() : null;
            key = key != null ? key.Trim() : null;
            if (keys.Count == 0 || String.IsNullOrEmpty(key) || !keys.Any(k => FixedTimeEquals(k, key)))
            {
                code = HttpStatusCode.Unauthorized;
                message = "Thiếu hoặc sai khoá X-API-Key";
                return false;
            }
            List<string> ips = HisCongMuaSamCFG.ALLOWED_IPS;
            if (ips.Count > 0 && (ip == null || !ips.Contains(ip)))
            {
                code = HttpStatusCode.Forbidden;
                message = "Địa chỉ IP chưa được đăng ký với HIS";
                return false;
            }
            code = HttpStatusCode.OK;
            message = null;
            return true;
        }

        /// <summary>So sanh khong lo thoi gian theo vi tri ky tu sai.</summary>
        private static bool FixedTimeEquals(string a, string b)
        {
            if (a == null || b == null) return false;
            byte[] x = Encoding.UTF8.GetBytes(a);
            byte[] y = Encoding.UTF8.GetBytes(b);
            int diff = x.Length ^ y.Length;
            for (int i = 0; i < x.Length && i < y.Length; i++)
            {
                diff |= x[i] ^ y[i];
            }
            return diff == 0;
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

        private HttpResponseMessage Json(HttpStatusCode code, object body)
        {
            HttpResponseMessage response = new HttpResponseMessage(code);
            response.Content = new StringContent(JsonConvert.SerializeObject(body, JSON_SETTINGS), Encoding.UTF8, "application/json");
            return response;
        }

        /// <summary>So thap phan bo so 0 thua o cuoi (500.000000 -> 500), khong lam tron.</summary>
        private class CmsDecimalConverter : JsonConverter
        {
            public override bool CanConvert(Type objectType)
            {
                return objectType == typeof(decimal) || objectType == typeof(decimal?);
            }

            public override bool CanRead
            {
                get { return false; }
            }

            public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
            {
                throw new NotSupportedException();
            }

            public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
            {
                if (value == null)
                {
                    writer.WriteNull();
                    return;
                }
                writer.WriteRawValue(((decimal)value).ToString("0.############################", CultureInfo.InvariantCulture));
            }
        }
    }
}
