using Inventec.Core;
using Inventec.Common.Logging;
using MOS.API.Base;
using MOS.MANAGER.HisSupplyOrderDetail;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisSupplyOrderDetailController : BaseApiController
    {
        /// <summary>
        /// Dong don kem ten mat hang, don vi va luong da ve / da nhap theo phieu nhap doi chieu. Loc theo SUPPLY_ORDER_ID / SUPPLY_ORDER_IDs
        /// </summary>
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisSupplyOrderDetailFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisSupplyOrderDetailFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HisSupplyOrderDetailSDO>> result = new ApiResultObject<List<HisSupplyOrderDetailSDO>>(null);
                if (param != null)
                {
                    HisSupplyOrderDetailManager mng = new HisSupplyOrderDetailManager(param.CommonParam);
                    result = mng.GetSdo(param.ApiData);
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
