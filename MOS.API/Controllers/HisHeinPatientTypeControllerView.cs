using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisHeinPatientType;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisHeinPatientTypeController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisHeinPatientTypeViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisHeinPatientTypeViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_HEIN_PATIENT_TYPE>> result = new ApiResultObject<List<V_HIS_HEIN_PATIENT_TYPE>>(null);
                if (param != null)
                {
                    HisHeinPatientTypeManager mng = new HisHeinPatientTypeManager(param.CommonParam);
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
