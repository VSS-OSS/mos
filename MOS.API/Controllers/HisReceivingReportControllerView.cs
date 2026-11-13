using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisReceivingReport;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisReceivingReportController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisReceivingReportViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisReceivingReportViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_RECEIVING_REPORT>> result = new ApiResultObject<List<V_HIS_RECEIVING_REPORT>>(null);
                if (param != null)
                {
                    HisReceivingReportManager mng = new HisReceivingReportManager(param.CommonParam);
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
