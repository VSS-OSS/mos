using System;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Routing;

namespace MOS.API.Base
{
    public class LogRawJsonRequestHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
        {
            try
            {
                IHttpRouteData routeData = request.GetRouteData();
                if (routeData != null)
                {
                    object controllerObj;
                    object actionObj;

                    routeData.Values.TryGetValue("controller", out controllerObj);
                    routeData.Values.TryGetValue("action", out actionObj);

                    string controller = controllerObj != null ? controllerObj.ToString() : string.Empty;
                    string action = actionObj != null ? actionObj.ToString() : string.Empty;

                    // CHỈ log đúng API Napas/reconciliation
                    if (controller == "apg" && action == "reconciliation")
                    {
                        if (request.Content != null)
                        {
                            string json = await request.Content.ReadAsStringAsync();
                            Inventec.Common.Logging.LogSystem.Info("[RAW_JSON_INPUT][Napas.reconciliation] " + json);
                            // PHẢI gán lại content
                            request.Content = new StringContent( json, Encoding.UTF8,"application/json");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
