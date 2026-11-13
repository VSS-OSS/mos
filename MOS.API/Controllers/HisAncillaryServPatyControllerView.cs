using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisAncillaryServPaty;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisAncillaryServPatyController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisAncillaryServPatyViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisAncillaryServPatyViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_ANCILLARY_SERV_PATY>> result = new ApiResultObject<List<V_HIS_ANCILLARY_SERV_PATY>>(null);
                if (param != null)
                {
                    HisAncillaryServPatyManager mng = new HisAncillaryServPatyManager(param.CommonParam);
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
