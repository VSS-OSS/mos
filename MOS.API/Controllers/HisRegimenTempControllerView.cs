using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisRegimenTemp;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisRegimenTempController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisRegimenTempViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisRegimenTempViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_REGIMEN_TEMP>> result = new ApiResultObject<List<V_HIS_REGIMEN_TEMP>>(null);
                if (param != null)
                {
                    HisRegimenTempManager mng = new HisRegimenTempManager(param.CommonParam);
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
