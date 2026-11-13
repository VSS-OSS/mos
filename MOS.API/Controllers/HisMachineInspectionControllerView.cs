using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisMachineInspection;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisMachineInspectionController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisMachineInspectionViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisMachineInspectionViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_MACHINE_INSPECTION>> result = new ApiResultObject<List<V_HIS_MACHINE_INSPECTION>>(null);
                if (param != null)
                {
                    HisMachineInspectionManager mng = new HisMachineInspectionManager(param.CommonParam);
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
