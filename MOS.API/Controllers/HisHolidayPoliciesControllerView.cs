using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisHolidayPolicies;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisHolidayPoliciesController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisHolidayPoliciesViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisHolidayPoliciesViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_HOLIDAY_POLICIES>> result = new ApiResultObject<List<V_HIS_HOLIDAY_POLICIES>>(null);
                if (param != null)
                {
                    HisHolidayPoliciesManager mng = new HisHolidayPoliciesManager(param.CommonParam);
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
