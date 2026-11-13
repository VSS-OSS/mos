using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisConsultationReg;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisConsultationRegController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisConsultationRegViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisConsultationRegViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_CONSULTATION_REG>> result = new ApiResultObject<List<V_HIS_CONSULTATION_REG>>(null);
                if (param != null)
                {
                    HisConsultationRegManager mng = new HisConsultationRegManager(param.CommonParam);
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
