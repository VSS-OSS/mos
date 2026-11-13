using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisBidMatyAdjust;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisBidMatyAdjustController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisBidMatyAdjustViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisBidMatyAdjustViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_BID_MATY_ADJUST>> result = new ApiResultObject<List<V_HIS_BID_MATY_ADJUST>>(null);
                if (param != null)
                {
                    HisBidMatyAdjustManager mng = new HisBidMatyAdjustManager(param.CommonParam);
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
