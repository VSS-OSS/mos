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
using MOS.MANAGER.Vietinbank;

namespace MOS.API.Controllers
{
    [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
    [Route("api/vietinbank/v1")]
    public class VietinbankController : BaseApiController
    {
        //Api truy vấn hóa đơn Vietinbank - CTG
        [HttpPost]
        [ActionName("inq-bill")]
        [AllowAnonymous]
        public IHttpActionResult InqBill(VietinbankV1InqBillTDO tdo)
        {
            try
            {
                ApiResultObject<VietinbankResultTDO<VietinbankV1InqBillResultTDO>> result = null;
                if (tdo != null)
                {
                    CommonParam CommonParam = new CommonParam();
                    VietinbankManager mng = new VietinbankManager(CommonParam);
                    result = mng.InqBill(tdo);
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
                    result = new ApiResultObject<VietinbankResultTDO<VietinbankV1InqBillResultTDO>>();
                    result.Data = new VietinbankResultTDO<VietinbankV1InqBillResultTDO>();
                    result.Data.data = null;
                    return new ApiResult(result.Data, this.ActionContext);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        //Api truy vấn hóa đơn Vietinbank - CTG
        [HttpPost]
        [ActionName("notify-bill")]
        [AllowAnonymous]
        public IHttpActionResult NotifyBill(VietinbankV1NotifyBillTDO tdo)
        {
            try
            {
                ApiResultObject<VietinbankV1NotifyBillResultTDO> result = null;
                if (tdo != null)
                {
                    CommonParam CommonParam = new CommonParam();
                    VietinbankManager mng = new VietinbankManager(CommonParam);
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
                    result = new ApiResultObject<VietinbankV1NotifyBillResultTDO>();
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