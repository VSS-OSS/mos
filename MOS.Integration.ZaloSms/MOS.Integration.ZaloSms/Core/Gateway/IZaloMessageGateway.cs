using System.Threading.Tasks;

namespace MOS.Integration.ZaloSms.Gateway
{
    /// <summary>
    /// Abstraction over Zalo send/template APIs. Implementations: OneSmsGateway, FnsZnsGateway.
    /// </summary>
    public interface IZaloMessageGateway
    {
        Task<SendMessageResponse> SendMessageAsync(SendMessageRequest request);
        Task<GetTemplatesResponse> GetTemplatesAsync(string oaId);
    }
}
