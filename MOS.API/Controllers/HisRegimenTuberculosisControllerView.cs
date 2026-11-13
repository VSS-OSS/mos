using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisRegimenTuberculosis;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisRegimenTuberculosisController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisRegimenTuberculosisViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisRegimenTuberculosisViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_REGIMEN_TUBERCULOSIS>> result = new ApiResultObject<List<V_HIS_REGIMEN_TUBERCULOSIS>>(null);
                if (param != null)
                {
                    HisRegimenTuberculosisManager mng = new HisRegimenTuberculosisManager(param.CommonParam);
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
