using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisEcdsDiseaseCase;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisEcdsDiseaseCaseController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisEcdsDiseaseCaseViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisEcdsDiseaseCaseViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_ECDS_DISEASE_CASE>> result = new ApiResultObject<List<V_HIS_ECDS_DISEASE_CASE>>(null);
                if (param != null)
                {
                    HisEcdsDiseaseCaseManager mng = new HisEcdsDiseaseCaseManager(param.CommonParam);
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
