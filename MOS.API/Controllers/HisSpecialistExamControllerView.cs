using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisSpecialistExam;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisSpecialistExamController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisSpecialistExamViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult Get(ApiParam<HisSpecialistExamViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_SPECIALIST_EXAM>> result = new ApiResultObject<List<V_HIS_SPECIALIST_EXAM>>(null);
                if (param != null)
                {
                    HisSpecialistExamManager mng = new HisSpecialistExamManager(param.CommonParam);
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
