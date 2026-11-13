using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisAlertReceive;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisAlertReceiveController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisAlertReceiveViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisAlertReceiveViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_ALERT_RECEIVE>> result = new ApiResultObject<List<V_HIS_ALERT_RECEIVE>>(null);
                if (param != null)
                {
                    HisAlertReceiveManager mng = new HisAlertReceiveManager(param.CommonParam);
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
