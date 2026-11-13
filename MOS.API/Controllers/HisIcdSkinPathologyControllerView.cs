using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisIcdSkinPathology;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisIcdSkinPathologyController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisIcdSkinPathologyViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisIcdSkinPathologyViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_ICD_SKIN_PATHOLOGY>> result = new ApiResultObject<List<V_HIS_ICD_SKIN_PATHOLOGY>>(null);
                if (param != null)
                {
                    HisIcdSkinPathologyManager mng = new HisIcdSkinPathologyManager(param.CommonParam);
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
