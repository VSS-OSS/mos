using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisExpMedimateUsed;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisExpMedimateUsedController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisExpMedimateUsedViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisExpMedimateUsedViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_EXP_MEDIMATE_USED>> result = new ApiResultObject<List<V_HIS_EXP_MEDIMATE_USED>>(null);
                if (param != null)
                {
                    HisExpMedimateUsedManager mng = new HisExpMedimateUsedManager(param.CommonParam);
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
