using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisCustomerSourceDt;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisCustomerSourceDtController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisCustomerSourceDtViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisCustomerSourceDtViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_CUSTOMER_SOURCE_DT>> result = new ApiResultObject<List<V_HIS_CUSTOMER_SOURCE_DT>>(null);
                if (param != null)
                {
                    HisCustomerSourceDtManager mng = new HisCustomerSourceDtManager(param.CommonParam);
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
