using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisRecordInspectionImp;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisRecordInspectionImpController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisRecordInspectionImpFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisRecordInspectionImpFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_RECORD_INSPECTION_IMP>> result = new ApiResultObject<List<HIS_RECORD_INSPECTION_IMP>>(null);
                if (param != null)
                {
                    HisRecordInspectionImpManager mng = new HisRecordInspectionImpManager(param.CommonParam);
                    result = mng.Get(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("CreateList")]
        public ApiResult CreateList(ApiParam<List<HIS_RECORD_INSPECTION_IMP>> param)
        {
            try
            {
                ApiResultObject<List<HIS_RECORD_INSPECTION_IMP>> result = new ApiResultObject<List<HIS_RECORD_INSPECTION_IMP>>(null);
                if (param != null)
                {
                    HisRecordInspectionImpManager mng = new HisRecordInspectionImpManager(param.CommonParam);
                    result = mng.CreateList(param.ApiData);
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
