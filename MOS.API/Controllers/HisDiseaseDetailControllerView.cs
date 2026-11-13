using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisDiseaseDetail;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisDiseaseDetailController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisDiseaseDetailViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisDiseaseDetailViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_DISEASE_DETAIL>> result = new ApiResultObject<List<V_HIS_DISEASE_DETAIL>>(null);
                if (param != null)
                {
                    HisDiseaseDetailManager mng = new HisDiseaseDetailManager(param.CommonParam);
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
