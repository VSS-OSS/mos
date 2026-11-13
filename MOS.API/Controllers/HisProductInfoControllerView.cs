using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisProductInfo;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisProductInfoController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisProductInfoViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisProductInfoViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_PRODUCT_INFO>> result = new ApiResultObject<List<V_HIS_PRODUCT_INFO>>(null);
                if (param != null)
                {
                    HisProductInfoManager mng = new HisProductInfoManager(param.CommonParam);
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
