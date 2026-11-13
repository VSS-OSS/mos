using System;
using System.Threading.Tasks;

namespace MOS.Integration.ZaloSms.Gateway
{
    /// <summary>
    /// Adapter that wraps the legacy OneSMS (CONEK) implementation behind IZaloMessageGateway.
    /// </summary>
    public class OneSmsGateway : IZaloMessageGateway, IDisposable
    {
        private readonly IZaloApiClient _apiClient;
        private readonly IZaloSmsService _service;
        private bool _disposed;

        public OneSmsGateway(ZaloSmsOptions options, IZaloLogger logger)
        {
            if (options == null) throw new ArgumentNullException("options");
            // CONEK OneSMS dùng HTTPS, yêu cầu TLS 1.2; bật thêm cho .NET Framework (không xóa giao thức đang có).
            System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12;
            IZaloLogger log = logger ?? new ZaloLogger();
            _apiClient = new ZaloApiClient(options, log);
            _service = new ZaloSmsService(_apiClient, new PhoneValidator(), new ResponseHandler(), log, options);
        }

        public Task<SendMessageResponse> SendMessageAsync(SendMessageRequest request)
        {
            return _service.SendMessageAsync(request);
        }

        public Task<GetTemplatesResponse> GetTemplatesAsync(string oaId)
        {
            return _service.GetTemplatesAsync(oaId);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            var disposable = _apiClient as IDisposable;
            if (disposable != null) disposable.Dispose();
        }
    }
}
