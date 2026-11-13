using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MOS.Integration.ZaloSms
{
    /// <summary>
    /// Main service interface for sending Zalo messages and querying status.
    /// </summary>
    public interface IZaloSmsService
    {
        Task<SendMessageResponse> SendMessageAsync(SendMessageRequest request);
        Task<StatusResponse> CheckStatusAsync(string referentId);
        Task<GetTemplatesResponse> GetTemplatesAsync(string oaId);
    }

    /// <summary>
    /// High level service that validates input, builds payloads and calls IZaloApiClient.
    /// </summary>
    public class ZaloSmsService : IZaloSmsService
    {
        private readonly IZaloApiClient _apiClient;
        private readonly IPhoneValidator _phoneValidator;
        private readonly IResponseHandler _responseHandler;
        private readonly IZaloLogger _logger;
        private readonly ZaloSmsOptions _options;

        public ZaloSmsService(
            IZaloApiClient apiClient,
            IPhoneValidator phoneValidator,
            IResponseHandler responseHandler,
            IZaloLogger logger,
            ZaloSmsOptions options)
        {
            if (apiClient == null) throw new ArgumentNullException("apiClient");
            if (phoneValidator == null) throw new ArgumentNullException("phoneValidator");
            if (responseHandler == null) throw new ArgumentNullException("responseHandler");
            if (options == null) throw new ArgumentNullException("options");

            _apiClient = apiClient;
            _phoneValidator = phoneValidator;
            _responseHandler = responseHandler;
            _logger = logger ?? new ZaloLogger();
            _options = options;
        }

        public async Task<SendMessageResponse> SendMessageAsync(SendMessageRequest request)
        {
            try
            {
                if (request == null)
                {
                    throw new ZaloSmsException("Request cannot be null");
                }

                if (string.IsNullOrEmpty(request.PhoneNumber))
                {
                    throw new ZaloSmsException("Phone number is required");
                }

                if (string.IsNullOrEmpty(request.TemplateId))
                {
                    throw new ZaloSmsException("TemplateId is required");
                }

                if (!_phoneValidator.ValidateFormat(request.PhoneNumber))
                {
                    throw new ZaloSmsException("Invalid phone format");
                }

                request.PhoneNumber = _phoneValidator.NormalizePhoneNumber(request.PhoneNumber);

                if (string.IsNullOrEmpty(request.Id))
                {
                    request.Id = Guid.NewGuid().ToString();
                }

                _logger.LogInfo("Sending Zalo message. RequestId=" + request.Id + ", Phone=" + request.PhoneNumber + ", TemplateId=" + request.TemplateId);

                IDictionary<string, object> payload = BuildSendSmsPayload(request);

                IDictionary<string, object> apiResponse = await _apiClient.SendSmsAsync(payload).ConfigureAwait(false);

                SendMessageResponse response = _responseHandler.MapSendMessageResponse(apiResponse, request.Id);

                _logger.LogInfo("Zalo SendSMSZalo response. RequestId=" + request.Id + ", Success=" + response.Success + ", Code=" + response.ErrorCode);

                return response;
            }
            catch (ZaloSmsException)
            {
                // Already logged or expected.
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError("Unexpected error in SendMessageAsync: " + ex.Message, ex);
                throw new ZaloSmsException("Failed to send Zalo message", ex);
            }
        }

        public async Task<StatusResponse> CheckStatusAsync(string referentId)
        {
            try
            {
                if (string.IsNullOrEmpty(referentId))
                {
                    throw new ZaloSmsException("referentId is required");
                }

                IDictionary<string, object> payload = new Dictionary<string, object>();
                payload["username"] = _options.Username;
                payload["password"] = _options.Password;
                payload["referentid"] = referentId;

                _logger.LogInfo("Calling ReceiveMessageZalo for referentId=" + referentId);

                IDictionary<string, object> apiResponse = await _apiClient.ReceiveMessageStatusAsync(payload).ConfigureAwait(false);

                StatusResponse result = _responseHandler.MapStatusResponse(apiResponse);

                _logger.LogInfo("ReceiveMessageZalo result. referentId=" + result.ReferentId + ", dlvr_status=" + result.RawDeliveryStatus + ", mapped=" + result.DeliveryStatus);

                return result;
            }
            catch (ZaloSmsException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError("Unexpected error in CheckStatusAsync: " + ex.Message, ex);
                throw new ZaloSmsException("Failed to check Zalo message status", ex);
            }
        }

        public async Task<GetTemplatesResponse> GetTemplatesAsync(string oaId)
        {
            try
            {
                int parsedOaId;
                if (!int.TryParse(oaId, out parsedOaId))
                {
                    throw new ZaloSmsException("oaId must be an integer string");
                }

                IDictionary<string, object> payload = new Dictionary<string, object>();
                payload["username"] = _options.Username;
                payload["password"] = _options.Password;
                payload["oaid"] = parsedOaId;

                _logger.LogInfo("Calling GetTemplateZaloByOa for oaid=" + parsedOaId);

                IDictionary<string, object> apiResponse = await _apiClient.GetTemplatesByOaAsync(payload).ConfigureAwait(false);

                GetTemplatesResponse result = _responseHandler.MapTemplatesResponse(apiResponse);

                _logger.LogInfo("GetTemplateZaloByOa result. Success=" + result.Success + ", Count=" + result.Templates.Count);

                return result;
            }
            catch (ZaloSmsException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError("Unexpected error in GetTemplatesAsync: " + ex.Message, ex);
                throw new ZaloSmsException("Failed to get Zalo templates", ex);
            }
        }

        private IDictionary<string, object> BuildSendSmsPayload(SendMessageRequest request)
        {
            IDictionary<string, object> payload = new Dictionary<string, object>();

            payload["id"] = request.Id;
            payload["username"] = _options.Username;
            payload["password"] = _options.Password;
            payload["brandname"] = _options.BrandName;
            payload["phone"] = request.PhoneNumber;
            payload["template_id"] = request.TemplateId;
            payload["template_data"] = request.TemplateData ?? new Dictionary<string, string>();
            payload["type_send"] = (int)request.MessageType;
            payload["resend_sms"] = _options.EnableResendSms ? 1 : 0;

            if (!string.IsNullOrEmpty(request.FallbackSmsContent))
            {
                payload["message_sms"] = request.FallbackSmsContent;
            }

            if (!string.IsNullOrEmpty(_options.BrandNameSms))
            {
                payload["brandname_sms"] = _options.BrandNameSms;
            }

            payload["unicode"] = request.UseUnicode ? 1 : 0;

            return payload;
        }
    }
}
