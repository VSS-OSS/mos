using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisDepaPatientType;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisDepaPatientTypeController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisDepaPatientTypeViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisDepaPatientTypeViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_DEPA_PATIENT_TYPE>> result = new ApiResultObject<List<V_HIS_DEPA_PATIENT_TYPE>>(null);
                if (param != null)
                {
                    HisDepaPatientTypeManager mng = new HisDepaPatientTypeManager(param.CommonParam);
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
