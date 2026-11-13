using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisPreparationsBlood;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisPreparationsBloodController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisPreparationsBloodViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisPreparationsBloodViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_PREPARATIONS_BLOOD>> result = new ApiResultObject<List<V_HIS_PREPARATIONS_BLOOD>>(null);
                if (param != null)
                {
                    HisPreparationsBloodManager mng = new HisPreparationsBloodManager(param.CommonParam);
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
