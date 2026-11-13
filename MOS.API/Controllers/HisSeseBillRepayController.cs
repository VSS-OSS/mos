using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisSeseBillRepay;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
    public partial class HisSeseBillRepayController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisSeseBillRepayFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisSeseBillRepayFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_SESE_BILL_REPAY>> result = new ApiResultObject<List<HIS_SESE_BILL_REPAY>>(null);
                if (param != null)
                {
                    HisSeseBillRepayManager mng = new HisSeseBillRepayManager(param.CommonParam);
                    result = mng.Get(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }
    }
}
