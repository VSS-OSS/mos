using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisCareerTitle;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisCareerTitleController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisCareerTitleFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisCareerTitleFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_CAREER_TITLE>> result = new ApiResultObject<List<HIS_CAREER_TITLE>>(null);
                if (param != null)
                {
                    HisCareerTitleManager mng = new HisCareerTitleManager(param.CommonParam);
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
        public ApiResult Create(ApiParam<HIS_CAREER_TITLE> param)
        {
            try
            {
                ApiResultObject<HIS_CAREER_TITLE> result = new ApiResultObject<HIS_CAREER_TITLE>(null);
                if (param != null)
                {
                    HisCareerTitleManager mng = new HisCareerTitleManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HIS_CAREER_TITLE> param)
        {
            try
            {
                ApiResultObject<HIS_CAREER_TITLE> result = new ApiResultObject<HIS_CAREER_TITLE>(null);
                if (param != null)
                {
                    HisCareerTitleManager mng = new HisCareerTitleManager(param.CommonParam);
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
                    HisCareerTitleManager mng = new HisCareerTitleManager(param.CommonParam);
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
                ApiResultObject<HIS_CAREER_TITLE> result = new ApiResultObject<HIS_CAREER_TITLE>(null);
                if (param != null && param.ApiData != null)
                {
                    HisCareerTitleManager mng = new HisCareerTitleManager(param.CommonParam);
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
            ApiResultObject<HIS_CAREER_TITLE> result = null;
            if (param != null && param.ApiData != null)
            {
                HisCareerTitleManager mng = new HisCareerTitleManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }
    }
}
