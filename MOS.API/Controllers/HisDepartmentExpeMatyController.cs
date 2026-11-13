using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisDepartmentExpeMaty;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisDepartmentExpeMatyController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisDepartmentExpeMatyFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisDepartmentExpeMatyFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_DEPARTMENT_EXPE_MATY>> result = new ApiResultObject<List<HIS_DEPARTMENT_EXPE_MATY>>(null);
                if (param != null)
                {
                    HisDepartmentExpeMatyManager mng = new HisDepartmentExpeMatyManager(param.CommonParam);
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
        public ApiResult Create(ApiParam<HIS_DEPARTMENT_EXPE_MATY> param)
        {
            try
            {
                ApiResultObject<HIS_DEPARTMENT_EXPE_MATY> result = new ApiResultObject<HIS_DEPARTMENT_EXPE_MATY>(null);
                if (param != null)
                {
                    HisDepartmentExpeMatyManager mng = new HisDepartmentExpeMatyManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HIS_DEPARTMENT_EXPE_MATY> param)
        {
            try
            {
                ApiResultObject<HIS_DEPARTMENT_EXPE_MATY> result = new ApiResultObject<HIS_DEPARTMENT_EXPE_MATY>(null);
                if (param != null)
                {
                    HisDepartmentExpeMatyManager mng = new HisDepartmentExpeMatyManager(param.CommonParam);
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
                    HisDepartmentExpeMatyManager mng = new HisDepartmentExpeMatyManager(param.CommonParam);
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
                ApiResultObject<HIS_DEPARTMENT_EXPE_MATY> result = new ApiResultObject<HIS_DEPARTMENT_EXPE_MATY>(null);
                if (param != null && param.ApiData != null)
                {
                    HisDepartmentExpeMatyManager mng = new HisDepartmentExpeMatyManager(param.CommonParam);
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
            ApiResultObject<HIS_DEPARTMENT_EXPE_MATY> result = null;
            if (param != null && param.ApiData != null)
            {
                HisDepartmentExpeMatyManager mng = new HisDepartmentExpeMatyManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }
    }
}
