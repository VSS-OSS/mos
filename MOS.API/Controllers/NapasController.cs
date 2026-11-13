using Inventec.Common.Logging;
using MOS.API.Base;
using MOS.TDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Http;
using System.Net.Http;
using Inventec.Core;
using MOS.MANAGER.Napas;

namespace MOS.API.Controllers
{
    [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
    [Route("/apg")]
    public class NapasController : BaseApiController
    {
        [HttpPost]
        [AllowAnonymous]
        public IHttpActionResult Notification(NapasNotificationRequestTDO tdo)
        {
            try
            {
                ApiResultObject<NapasNotificationResponseTDO> result = null;
                if (tdo != null)
                {
                    //// Lấy header từ request
                    //var headers = Request.Headers;

                    //// Tạo model từ header
                    //var headerModel = new NapasHeaderTDO
                    //{
                    //    MessageIdentifier = headers.Contains("messageIdentifier") ? headers.GetValues("messageIdentifier").FirstOrDefault() : null,
                    //    CreationDateTime = headers.Contains("creationDateTime") ? headers.GetValues("creationDateTime").FirstOrDefault() : null,
                    //    SenderReference = headers.Contains("senderReference") ? headers.GetValues("senderReference").FirstOrDefault() : null,
                    //    SenderId = headers.Contains("senderId") ? headers.GetValues("senderId").FirstOrDefault() : null,
                    //    ReceiverId = headers.Contains("receiverId") ? headers.GetValues("receiverId").FirstOrDefault() : null,
                    //    Signature = headers.Contains("signature") ? headers.GetValues("signature").FirstOrDefault() : null
                    //};

                    CommonParam CommonParam = new CommonParam();
                    NapasManager mng = new NapasManager(CommonParam);
                    result = mng.NotifyBill(tdo);
                    if (result != null)
                    {
                        return new ApiResult(result.Data, this.ActionContext);
                    }
                    else
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound, "Not Found!"));
                    }
                }
                else
                {
                    result = new ApiResultObject<NapasNotificationResponseTDO>();
                    result.Data = new NapasNotificationResponseTDO();
                    return new ApiResult(result.Data, this.ActionContext);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost] 
        [AllowAnonymous]
        public IHttpActionResult reconciliation(NapasReconciliationRequestTDO data)
        {
            try
            {
                ApiResultObject<NapasReconciliationResponseTDO> result = null;
                Inventec.Common.Logging.LogSystem.Info("[reconciliation] " + result);
                if(data != null)
                {
                    CommonParam param = new CommonParam();
                    NapasManager mng = new NapasManager(param);
                    result = mng.Reconciliation(data);
                    if (result != null)
                    {
                        return new ApiResult(result.Data, this.ActionContext);
                    }
                    else
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound, "Not Found!"));
                    }
                }
                else
                {
                    result = new ApiResultObject<NapasReconciliationResponseTDO>();
                    result.Data = new NapasReconciliationResponseTDO();
                    return new ApiResult(result.Data, this.ActionContext);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }
    }
}