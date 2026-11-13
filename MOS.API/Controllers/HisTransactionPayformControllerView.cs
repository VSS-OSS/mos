using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisTransactionPayform;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisTransactionPayformController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisTransactionPayformViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisTransactionPayformViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_TRANSACTION_PAYFORM>> result = new ApiResultObject<List<V_HIS_TRANSACTION_PAYFORM>>(null);
                if (param != null)
                {
                    HisTransactionPayformManager mng = new HisTransactionPayformManager(param.CommonParam);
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
