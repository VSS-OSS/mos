using Inventec.Core;
using MOS.API.Base;
using MOS.MANAGER.HisTransReq;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Description;

namespace MOS.API.Controllers
{
    [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
    public class PaymentHluController : BaseApiController
    {
        [HttpPost]
        [ActionName("getbill")]
        [AllowAnonymous]
        public IHttpActionResult getbill(GetBillTDO param)
        {
            try
            {
                BillResultTDO result = new BillResultTDO();
                if (param != null)
                {
                    CommonParam CommonParam = new CommonParam();
                    HisTransReqManager mng = new HisTransReqManager(CommonParam);
                    ApiResultObject<BillResultTDO> resultData = mng.GetBillLPBank(param);
                    if (resultData != null && resultData.Data != null)
                    {
                        result = resultData.Data;
                    }
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("paybill")]
        [ResponseType(typeof(BillResultTDO))]
        [AllowAnonymous]
        public IHttpActionResult paybill(PayBillTDO param)
        {
            try
            {
                BillResultTDO result = new BillResultTDO();
                if (param != null)
                {
                    CommonParam CommonParam = new CommonParam();
                    HisTransReqManager mng = new HisTransReqManager(CommonParam);
                    ApiResultObject<BillResultTDO> resultData = mng.QrPaymentLPBank(param);
                    if (resultData != null && resultData.Data != null)
                    {
                        result = resultData.Data;
                    }
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }
        
    }
}