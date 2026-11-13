using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisStockDataError;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisStockDataErrorController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisStockDataErrorViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisStockDataErrorViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_STOCK_DATA_ERROR>> result = new ApiResultObject<List<V_HIS_STOCK_DATA_ERROR>>(null);
                if (param != null)
                {
                    HisStockDataErrorManager mng = new HisStockDataErrorManager(param.CommonParam);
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
