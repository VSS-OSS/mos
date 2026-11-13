using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisOverdoseReason;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisOverdoseReasonController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisOverdoseReasonViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisOverdoseReasonViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_OVERDOSE_REASON>> result = new ApiResultObject<List<V_HIS_OVERDOSE_REASON>>(null);
                if (param != null)
                {
                    HisOverdoseReasonManager mng = new HisOverdoseReasonManager(param.CommonParam);
                    result = mng.GetView(param.ApiData);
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
