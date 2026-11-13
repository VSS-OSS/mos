using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisSurgQuota;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisSurgQuotaController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisSurgQuotaViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisSurgQuotaViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_SURG_QUOTA>> result = new ApiResultObject<List<V_HIS_SURG_QUOTA>>(null);
                if (param != null)
                {
                    HisSurgQuotaManager mng = new HisSurgQuotaManager(param.CommonParam);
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
