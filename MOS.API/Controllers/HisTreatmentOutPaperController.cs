using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisTreatmentOutPaper;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    /// <summary>
    /// Separate discharge paper (HIS_TREATMENT_OUT_PAPER).
    /// Only Get and Save are exposed: every write goes through the Save business checks.
    /// </summary>
    public partial class HisTreatmentOutPaperController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisTreatmentOutPaperFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisTreatmentOutPaperFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT_OUT_PAPER>> result = new ApiResultObject<List<HIS_TREATMENT_OUT_PAPER>>(null);
                if (param != null)
                {
                    HisTreatmentOutPaperManager mng = new HisTreatmentOutPaperManager(param.CommonParam);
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
        [ActionName("Save")]
        public ApiResult Save(ApiParam<HisTreatmentOutPaperSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT_OUT_PAPER> result = new ApiResultObject<HIS_TREATMENT_OUT_PAPER>(null);
                if (param != null)
                {
                    HisTreatmentOutPaperManager mng = new HisTreatmentOutPaperManager(param.CommonParam);
                    result = mng.Save(param.ApiData);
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
