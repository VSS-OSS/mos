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
using MOS.MANAGER.Vietcombank;
using System.Web.Helpers;

namespace MOS.API.Controllers
{
    [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
    public partial class VCBPaymentController : BaseApiController
    {
        //Api truy vấn hóa đơn Vietcombank
        [HttpPost]
        [AllowAnonymous]
        [ActionName("Inquiry")]
        public IHttpActionResult Inquiry(VietcombankInquiryTDO tdo)
        {
            try
            {
                ApiResultObject<VietcombankInquiryResultTDO> result = null;
                if (tdo != null)
                {
                    CommonParam CommonParam = new CommonParam();
                    VietcombankManager mng = new VietcombankManager(CommonParam);
                    result = mng.Inquiry(tdo);
                    if (result != null)
                    {
                        return Ok(result.Data);
                    }
                    else
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound, "Not Found!"));
                    }
                }
                else
                {
                    return NotFound();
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
        [ActionName("Payment")]
        [AllowAnonymous]
        public IHttpActionResult Payment(VietcombankPaymentTDO tdo)
        {
            try
            {
                ApiResultObject<VietcombankPaymentResultTDO> result = null;
                if (tdo != null)
                {
                    CommonParam CommonParam = new CommonParam();
                    VietcombankManager mng = new VietcombankManager(CommonParam);
                    result = mng.Payment(tdo);
                    if (result != null)
                    {
                        return Ok(result.Data);
                    }
                    else
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound, "Not Found!"));
                    }
                }
                else
                {
                    return NotFound();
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