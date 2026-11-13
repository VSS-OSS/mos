using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisBltyPreparations;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisBltyPreparationsController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisBltyPreparationsViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisBltyPreparationsViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_BLTY_PREPARATIONS>> result = new ApiResultObject<List<V_HIS_BLTY_PREPARATIONS>>(null);
                if (param != null)
                {
                    HisBltyPreparationsManager mng = new HisBltyPreparationsManager(param.CommonParam);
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
