using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;

namespace MOS.API.Base
{
    public class ApiBadRequestResult<T> : IHttpActionResult
    {
        private readonly HttpRequestMessage _request;
        private readonly T _reason;

        public ApiBadRequestResult(HttpRequestMessage request, T reason)
        {
            _request = request;
            _reason = reason;
        }

        public Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
        {
            var response = _request.CreateResponse(HttpStatusCode.BadRequest, _reason);
            return Task.FromResult(response);
        }
    }
}