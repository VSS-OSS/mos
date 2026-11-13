using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisPayFormBankFee;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisPayFormBankFeeController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisPayFormBankFeeViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisPayFormBankFeeViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_PAY_FORM_BANK_FEE>> result = new ApiResultObject<List<V_HIS_PAY_FORM_BANK_FEE>>(null);
                if (param != null)
                {
                    HisPayFormBankFeeManager mng = new HisPayFormBankFeeManager(param.CommonParam);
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
