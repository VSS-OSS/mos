using System;
using System.Collections;
using System.Collections.Generic;

namespace MOS.Integration.ZaloSms
{
    public interface IResponseHandler
    {
        SendMessageResponse MapSendMessageResponse(IDictionary<string, object> apiResponse, string requestId);
        StatusResponse MapStatusResponse(IDictionary<string, object> apiResponse);
        GetTemplatesResponse MapTemplatesResponse(IDictionary<string, object> apiResponse);
    }

    /// <summary>
    /// Maps raw JSON dictionaries returned by Zalo API into strongly typed models.
    /// </summary>
    public class ResponseHandler : IResponseHandler
    {
        public SendMessageResponse MapSendMessageResponse(IDictionary<string, object> apiResponse, string requestId)
        {
            if (apiResponse == null)
            {
                throw new ZaloSmsException("SendSMSZalo response is null");
            }

            string code = GetString(apiResponse, "code");
            string message = GetString(apiResponse, "message");

            SendMessageResponse result = new SendMessageResponse();
            result.Id = requestId;
            result.ErrorCode = code;
            result.ErrorMessage = message;
            result.Success = string.Equals(code, "0", StringComparison.OrdinalIgnoreCase);
            result.ChannelUsed = result.Success ? "ZALO" : "NONE";
            result.SentTime = DateTime.Now;

            return result;
        }

        public StatusResponse MapStatusResponse(IDictionary<string, object> apiResponse)
        {
            if (apiResponse == null)
            {
                throw new ZaloSmsException("Status response is null");
            }

            StatusResponse result = new StatusResponse();

            // Two possible shapes: ReceiveMessageZalo API (has errcode/status) or webhook (has result only)
            string errCode = GetString(apiResponse, "errcode");
            string message = GetString(apiResponse, "message");
            string referentId = GetString(apiResponse, "referentid");

            result.ErrorCode = errCode;
            result.Message = message;
            result.ReferentId = referentId;

            IDictionary<string, object> statusObject = null;

            object tmp;
            if (apiResponse.TryGetValue("status", out tmp))
            {
                statusObject = tmp as IDictionary<string, object>;
            }

            if (statusObject == null && apiResponse.TryGetValue("result", out tmp))
            {
                statusObject = tmp as IDictionary<string, object>;
            }

            int dlvrStatus = 0;
            string receiveResult = null;

            if (statusObject != null)
            {
                dlvrStatus = GetInt(statusObject, "dlvr_status");
                receiveResult = GetString(statusObject, "receive_result");
                if (receiveResult == null)
                {
                    // webhook shape: "message" inside result
                    receiveResult = GetString(statusObject, "message");
                }
            }

            result.RawDeliveryStatus = dlvrStatus;
            result.DeliveryStatus = MapDeliveryStatus(dlvrStatus);
            result.ReceiveResult = receiveResult;

            return result;
        }

        public GetTemplatesResponse MapTemplatesResponse(IDictionary<string, object> apiResponse)
        {
            if (apiResponse == null)
            {
                throw new ZaloSmsException("GetTemplateZaloByOa response is null");
            }

            GetTemplatesResponse result = new GetTemplatesResponse();

            string code = GetString(apiResponse, "code");
            string message = GetString(apiResponse, "message");

            result.ErrorCode = code;
            result.Message = message;
            result.Success = string.Equals(code, "0", StringComparison.OrdinalIgnoreCase);

            object dataObj;
            if (apiResponse.TryGetValue("data", out dataObj))
            {
                IList list = dataObj as IList;
                if (list != null)
                {
                    foreach (object item in list)
                    {
                        IDictionary<string, object> templateDict = item as IDictionary<string, object>;
                        if (templateDict == null)
                        {
                            continue;
                        }

                        ZaloTemplate template = new ZaloTemplate();
                        template.TemplateId = GetInt(templateDict, "template_id");
                        template.Content = GetString(templateDict, "content");
                        template.Param = GetString(templateDict, "param");
                        result.Templates.Add(template);
                    }
                }
            }

            return result;
        }

        private static string GetString(IDictionary<string, object> dict, string key)
        {
            object value;
            if (!dict.TryGetValue(key, out value) || value == null)
            {
                return null;
            }

            return value as string ?? Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture);
        }

        private static int GetInt(IDictionary<string, object> dict, string key)
        {
            object value;
            if (!dict.TryGetValue(key, out value) || value == null)
            {
                return 0;
            }

            if (value is int)
            {
                return (int)value;
            }

            if (value is long)
            {
                return (int)(long)value;
            }

            string s = value as string ?? Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture);
            int parsed;
            if (int.TryParse(s, out parsed))
            {
                return parsed;
            }

            return 0;
        }

        private static DeliveryStatus MapDeliveryStatus(int dlvrStatus)
        {
            if (dlvrStatus == 1)
            {
                return DeliveryStatus.Delivered;
            }

            if (dlvrStatus == 0 || dlvrStatus == -100 || dlvrStatus == -124)
            {
                // Retry-eligible, Zalo may trigger SMS fallback automatically.
                return DeliveryStatus.RetryEligible;
            }

            if (dlvrStatus < 0)
            {
                return DeliveryStatus.Failed;
            }

            return DeliveryStatus.Pending;
        }
    }
}
