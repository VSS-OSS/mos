using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisBidMetyAdjust;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisBidMetyAdjustController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisBidMetyAdjustViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisBidMetyAdjustViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_BID_METY_ADJUST>> result = new ApiResultObject<List<V_HIS_BID_METY_ADJUST>>(null);
                if (param != null)
                {
                    HisBidMetyAdjustManager mng = new HisBidMetyAdjustManager(param.CommonParam);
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
