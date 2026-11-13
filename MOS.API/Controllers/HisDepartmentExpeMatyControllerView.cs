using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisDepartmentExpeMaty;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisDepartmentExpeMatyController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisDepartmentExpeMatyViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisDepartmentExpeMatyViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_DEPARTMENT_EXPE_MATY>> result = new ApiResultObject<List<V_HIS_DEPARTMENT_EXPE_MATY>>(null);
                if (param != null)
                {
                    HisDepartmentExpeMatyManager mng = new HisDepartmentExpeMatyManager(param.CommonParam);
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
