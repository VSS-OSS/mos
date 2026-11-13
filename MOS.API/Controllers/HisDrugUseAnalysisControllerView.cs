using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisDrugUseAnalysis;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisDrugUseAnalysisController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisDrugUseAnalysisViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisDrugUseAnalysisViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_DRUG_USE_ANALYSIS>> result = new ApiResultObject<List<V_HIS_DRUG_USE_ANALYSIS>>(null);
                if (param != null)
                {
                    HisDrugUseAnalysisManager mng = new HisDrugUseAnalysisManager(param.CommonParam);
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
