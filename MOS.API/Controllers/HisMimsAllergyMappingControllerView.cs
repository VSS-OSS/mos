using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisMimsAllergyMapping;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisMimsAllergyMappingController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisMimsAllergyMappingViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisMimsAllergyMappingViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_MIMS_ALLERGY_MAPPING>> result = new ApiResultObject<List<V_HIS_MIMS_ALLERGY_MAPPING>>(null);
                if (param != null)
                {
                    HisMimsAllergyMappingManager mng = new HisMimsAllergyMappingManager(param.CommonParam);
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
