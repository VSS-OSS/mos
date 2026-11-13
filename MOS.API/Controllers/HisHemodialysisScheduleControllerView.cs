using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisHemodialysisSchedule;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisHemodialysisScheduleController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisHemodialysisScheduleViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisHemodialysisScheduleViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_HEMODIALYSIS_SCHEDULE>> result = new ApiResultObject<List<V_HIS_HEMODIALYSIS_SCHEDULE>>(null);
                if (param != null)
                {
                    HisHemodialysisScheduleManager mng = new HisHemodialysisScheduleManager(param.CommonParam);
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
