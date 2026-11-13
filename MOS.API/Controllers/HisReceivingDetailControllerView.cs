using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisReceivingDetail;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisReceivingDetailController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisReceivingDetailViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisReceivingDetailViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_RECEIVING_DETAIL>> result = new ApiResultObject<List<V_HIS_RECEIVING_DETAIL>>(null);
                if (param != null)
                {
                    HisReceivingDetailManager mng = new HisReceivingDetailManager(param.CommonParam);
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
