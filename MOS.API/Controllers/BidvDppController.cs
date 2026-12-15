using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq;
using MOS.TDO;
using Newtonsoft.Json;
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
    /// BIDV Thu ho qua tai khoan dinh danh (Outbound) - BIDV goi vao HIS theo dac ta
    /// "Thu ho dinh danh Outbound" (BIDV 08/2026):
    ///   POST bidv/dpp/get-payment    : van tin khoan thanh toan theo paymentCode (TRANS_REQ_CODE)
    ///   POST bidv/dpp/notify-payment : bao co, gach no va tao giao dich
    /// Khong dung TokenCode ([AllowAnonymous]); API bao co xac thuc bang checksum HmacSHA256 (MOS.MANAGER.BIDV.SECRET_KEY).
    /// Luu y: khong dat 'using System.Web.Mvc' trong file nay - [AllowAnonymous] se bind sang MVC.
    /// </summary>
    [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
    public class BidvDppController : ApiController
    {
        private const string HEADER_REQUEST_TIME = "x-dpp-request-time";
        private const string HEADER_TRACEPARENT = "traceparent";
        private const string HEADER_RECEIVED_REQUEST_TIME = "x-dpp-received-request-time";
        private const string HEADER_RESPONSE_TIME = "x-dpp-response-time";
        private const string HEADER_RESPONSE_ID = "x-dpp-response-id";
        private const string TIME_FORMAT = "yyyy-MM-dd'T'HH:mm:ss.fffzzz";

        //Ma loi dac ta: 096 loi he thong
        private const string STATUS_SYSTEM_ERROR = "096";

        private static readonly JsonSerializerSettings JSON_SETTINGS = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        [HttpPost]
        [ActionName("get-payment")]
        [AllowAnonymous]
        public HttpResponseMessage GetPayment([FromBody]BidvDppGetPaymentTDO param)
        {
            return this.Execute("get-payment", requestTime => new HisTransReqManager(new CommonParam()).BidvDppGetPayment(param), true);
        }

        [HttpPost]
        [ActionName("notify-payment")]
        [AllowAnonymous]
        public HttpResponseMessage NotifyPayment([FromBody]BidvDppNotifyPaymentTDO param)
        {
            return this.Execute("notify-payment", requestTime => new HisTransReqManager(new CommonParam()).BidvDppNotifyPayment(param, requestTime), false);
        }

        private HttpResponseMessage Execute(string action, Func<string, ApiResultObject<BidvDppResultTDO>> func, bool hasPayload)
        {
            DateTimeOffset receivedTime = DateTimeOffset.Now;
            string requestTime = this.GetHeader(HEADER_REQUEST_TIME);
            string traceId = this.GetTraceId(this.GetHeader(HEADER_TRACEPARENT));
            LogSystem.Info("BIDV DPP: nhan " + action + " tu IP " + this.GetClientIp() + ", traceId " + traceId);

            BidvDppResultTDO body;
            try
            {
                ApiResultObject<BidvDppResultTDO> result = func(requestTime);
                body = result != null && result.Data != null ? result.Data : this.Error(STATUS_SYSTEM_ERROR, hasPayload);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                body = this.Error(STATUS_SYSTEM_ERROR, hasPayload);
            }

            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
            response.Content = new StringContent(JsonConvert.SerializeObject(body, JSON_SETTINGS), Encoding.UTF8, "application/json");
            response.Headers.TryAddWithoutValidation(HEADER_RECEIVED_REQUEST_TIME, receivedTime.ToString(TIME_FORMAT, CultureInfo.InvariantCulture));
            response.Headers.TryAddWithoutValidation(HEADER_RESPONSE_TIME, DateTimeOffset.Now.ToString(TIME_FORMAT, CultureInfo.InvariantCulture));
            if (!String.IsNullOrEmpty(traceId))
            {
                response.Headers.TryAddWithoutValidation(HEADER_RESPONSE_ID, traceId);
            }
            return response;
        }

        private BidvDppResultTDO Error(string statusCode, bool hasPayload)
        {
            BidvDppResultTDO body = new BidvDppResultTDO();
            body.statusCode = statusCode;
            body.desciption = "Lỗi hệ thống nhà cung cấp dịch vụ";
            body.description = body.desciption;
            if (hasPayload)
            {
                body.payload = new BidvDppPayloadTDO();
            }
            return body;
        }

        private string GetHeader(string name)
        {
            IEnumerable<string> values;
            return this.Request.Headers.TryGetValues(name, out values) && values != null ? values.FirstOrDefault() : null;
        }

        /// <summary>traceparent (W3C): version-traceId-parentId-flags -> traceId</summary>
        private string GetTraceId(string traceparent)
        {
            if (String.IsNullOrWhiteSpace(traceparent)) return null;
            string[] parts = traceparent.Trim().Split('-');
            return parts.Length >= 2 ? parts[1] : null;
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
    }
}
