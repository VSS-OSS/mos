using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisHivGroupPatient;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisHivGroupPatientController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisHivGroupPatientViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisHivGroupPatientViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_HIV_GROUP_PATIENT>> result = new ApiResultObject<List<V_HIS_HIV_GROUP_PATIENT>>(null);
                if (param != null)
                {
                    HisHivGroupPatientManager mng = new HisHivGroupPatientManager(param.CommonParam);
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
