using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisMimsMapping;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisMimsMappingController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisMimsMappingViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisMimsMappingViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_MIMS_MAPPING>> result = new ApiResultObject<List<V_HIS_MIMS_MAPPING>>(null);
                if (param != null)
                {
                    HisMimsMappingManager mng = new HisMimsMappingManager(param.CommonParam);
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
