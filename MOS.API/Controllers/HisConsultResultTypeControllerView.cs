using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisConsultResultType;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisConsultResultTypeController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisConsultResultTypeViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisConsultResultTypeViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_CONSULT_RESULT_TYPE>> result = new ApiResultObject<List<V_HIS_CONSULT_RESULT_TYPE>>(null);
                if (param != null)
                {
                    HisConsultResultTypeManager mng = new HisConsultResultTypeManager(param.CommonParam);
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
