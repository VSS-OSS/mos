using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisKskSytHcmM2;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
    public partial class HisKskSytHcmM2Controller : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisKskSytHcmM2FilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisKskSytHcmM2FilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_KSK_SYT_HCM_M2>> result = new ApiResultObject<List<HIS_KSK_SYT_HCM_M2>>(null);
                if (param != null)
                {
                    HisKskSytHcmM2Manager mng = new HisKskSytHcmM2Manager(param.CommonParam);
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
        [ActionName("Create")]
        public ApiResult Create(ApiParam<HIS_KSK_SYT_HCM_M2> param)
        {
            try
            {
                ApiResultObject<HIS_KSK_SYT_HCM_M2> result = new ApiResultObject<HIS_KSK_SYT_HCM_M2>(null);
                if (param != null)
                {
                    HisKskSytHcmM2Manager mng = new HisKskSytHcmM2Manager(param.CommonParam);
                    result = mng.Create(param.ApiData);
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
        [ActionName("Update")]
        public ApiResult Update(ApiParam<HIS_KSK_SYT_HCM_M2> param)
        {
            try
            {
                ApiResultObject<HIS_KSK_SYT_HCM_M2> result = new ApiResultObject<HIS_KSK_SYT_HCM_M2>(null);
                if (param != null)
                {
                    HisKskSytHcmM2Manager mng = new HisKskSytHcmM2Manager(param.CommonParam);
                    result = mng.Update(param.ApiData);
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
