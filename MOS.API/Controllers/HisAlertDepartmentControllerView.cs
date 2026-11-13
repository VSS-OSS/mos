using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisAlertDepartment;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisAlertDepartmentController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisAlertDepartmentViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisAlertDepartmentViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_ALERT_DEPARTMENT>> result = new ApiResultObject<List<V_HIS_ALERT_DEPARTMENT>>(null);
                if (param != null)
                {
                    HisAlertDepartmentManager mng = new HisAlertDepartmentManager(param.CommonParam);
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
