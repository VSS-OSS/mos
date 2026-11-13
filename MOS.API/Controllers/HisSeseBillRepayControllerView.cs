using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisSeseBillRepay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisSeseBillRepayController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisSeseBillRepayViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisSeseBillRepayViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_SESE_BILL_REPAY>> result = new ApiResultObject<List<V_HIS_SESE_BILL_REPAY>>(null);
                if (param != null)
                {
                    HisSeseBillRepayManager mng = new HisSeseBillRepayManager(param.CommonParam);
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
