using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisServiceExclusive;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisServiceExclusiveController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisServiceExclusiveViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisServiceExclusiveViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_SERVICE_EXCLUSIVE>> result = new ApiResultObject<List<V_HIS_SERVICE_EXCLUSIVE>>(null);
                if (param != null)
                {
                    HisServiceExclusiveManager mng = new HisServiceExclusiveManager(param.CommonParam);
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
