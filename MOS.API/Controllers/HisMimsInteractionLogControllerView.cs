using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisMimsInteractionLog;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisMimsInteractionLogController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisMimsInteractionLogViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisMimsInteractionLogViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_MIMS_INTERACTION_LOG>> result = new ApiResultObject<List<V_HIS_MIMS_INTERACTION_LOG>>(null);
                if (param != null)
                {
                    HisMimsInteractionLogManager mng = new HisMimsInteractionLogManager(param.CommonParam);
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
