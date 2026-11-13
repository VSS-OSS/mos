using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisTransactionDiscount;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisTransactionDiscountController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisTransactionDiscountViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisTransactionDiscountViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_TRANSACTION_DISCOUNT>> result = new ApiResultObject<List<V_HIS_TRANSACTION_DISCOUNT>>(null);
                if (param != null)
                {
                    HisTransactionDiscountManager mng = new HisTransactionDiscountManager(param.CommonParam);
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
