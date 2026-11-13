using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisTuberculosisTreat;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisTuberculosisTreatController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisTuberculosisTreatViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisTuberculosisTreatViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_TUBERCULOSIS_TREAT>> result = new ApiResultObject<List<V_HIS_TUBERCULOSIS_TREAT>>(null);
                if (param != null)
                {
                    HisTuberculosisTreatManager mng = new HisTuberculosisTreatManager(param.CommonParam);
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
