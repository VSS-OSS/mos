using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisServiceDefaultPaty;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisServiceDefaultPatyController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisServiceDefaultPatyViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisServiceDefaultPatyViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_SERVICE_DEFAULT_PATY>> result = new ApiResultObject<List<V_HIS_SERVICE_DEFAULT_PATY>>(null);
                if (param != null)
                {
                    HisServiceDefaultPatyManager mng = new HisServiceDefaultPatyManager(param.CommonParam);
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
