using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisPatientPackageDt;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisPatientPackageDtController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisPatientPackageDtViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisPatientPackageDtViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_PATIENT_PACKAGE_DT>> result = new ApiResultObject<List<V_HIS_PATIENT_PACKAGE_DT>>(null);
                if (param != null)
                {
                    HisPatientPackageDtManager mng = new HisPatientPackageDtManager(param.CommonParam);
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
