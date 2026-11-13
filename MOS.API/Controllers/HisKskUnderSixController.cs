using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisKskUnderSix;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisKskUnderSixController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisKskUnderSixFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisKskUnderSixFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_KSK_UNDER_SIX>> result = new ApiResultObject<List<HIS_KSK_UNDER_SIX>>(null);
                if (param != null)
                {
                    HisKskUnderSixManager mng = new HisKskUnderSixManager(param.CommonParam);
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
        public ApiResult Create(ApiParam<HIS_KSK_UNDER_SIX> param)
        {
            try
            {
                ApiResultObject<HIS_KSK_UNDER_SIX> result = new ApiResultObject<HIS_KSK_UNDER_SIX>(null);
                if (param != null)
                {
                    HisKskUnderSixManager mng = new HisKskUnderSixManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HIS_KSK_UNDER_SIX> param)
        {
            try
            {
                ApiResultObject<HIS_KSK_UNDER_SIX> result = new ApiResultObject<HIS_KSK_UNDER_SIX>(null);
                if (param != null)
                {
                    HisKskUnderSixManager mng = new HisKskUnderSixManager(param.CommonParam);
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

        [HttpPost]
        [ActionName("Delete")]
        public ApiResult Delete(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisKskUnderSixManager mng = new HisKskUnderSixManager(param.CommonParam);
                    result = mng.Delete(param.ApiData);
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
        [ActionName("ChangeLock")]
        public ApiResult ChangeLock(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<HIS_KSK_UNDER_SIX> result = new ApiResultObject<HIS_KSK_UNDER_SIX>(null);
                if (param != null && param.ApiData != null)
                {
                    HisKskUnderSixManager mng = new HisKskUnderSixManager(param.CommonParam);
                    result = mng.ChangeLock(param.ApiData);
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
        [ActionName("Lock")]
        public ApiResult Lock(ApiParam<long> param)
        {
            ApiResultObject<HIS_KSK_UNDER_SIX> result = null;
            if (param != null && param.ApiData != null)
            {
                HisKskUnderSixManager mng = new HisKskUnderSixManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }
    }
}
