using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisPatientBankAccount;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisPatientBankAccountController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisPatientBankAccountViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisPatientBankAccountViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_PATIENT_BANK_ACCOUNT>> result = new ApiResultObject<List<V_HIS_PATIENT_BANK_ACCOUNT>>(null);
                if (param != null)
                {
                    HisPatientBankAccountManager mng = new HisPatientBankAccountManager(param.CommonParam);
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
