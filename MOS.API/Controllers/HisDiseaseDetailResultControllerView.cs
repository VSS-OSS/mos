using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisDiseaseDetailResult;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisDiseaseDetailResultController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisDiseaseDetailResultViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisDiseaseDetailResultViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_DISEASE_DETAIL_RESULT>> result = new ApiResultObject<List<V_HIS_DISEASE_DETAIL_RESULT>>(null);
                if (param != null)
                {
                    HisDiseaseDetailResultManager mng = new HisDiseaseDetailResultManager(param.CommonParam);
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
