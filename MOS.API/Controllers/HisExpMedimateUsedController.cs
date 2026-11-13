using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisExpMedimateUsed;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisExpMedimateUsedController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisExpMedimateUsedFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisExpMedimateUsedFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_EXP_MEDIMATE_USED>> result = new ApiResultObject<List<HIS_EXP_MEDIMATE_USED>>(null);
                if (param != null)
                {
                    HisExpMedimateUsedManager mng = new HisExpMedimateUsedManager(param.CommonParam);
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
        public ApiResult Create(ApiParam<HIS_EXP_MEDIMATE_USED> param)
        {
            try
            {
                ApiResultObject<HIS_EXP_MEDIMATE_USED> result = new ApiResultObject<HIS_EXP_MEDIMATE_USED>(null);
                if (param != null)
                {
                    HisExpMedimateUsedManager mng = new HisExpMedimateUsedManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HIS_EXP_MEDIMATE_USED> param)
        {
            try
            {
                ApiResultObject<HIS_EXP_MEDIMATE_USED> result = new ApiResultObject<HIS_EXP_MEDIMATE_USED>(null);
                if (param != null)
                {
                    HisExpMedimateUsedManager mng = new HisExpMedimateUsedManager(param.CommonParam);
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
                    HisExpMedimateUsedManager mng = new HisExpMedimateUsedManager(param.CommonParam);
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
                ApiResultObject<HIS_EXP_MEDIMATE_USED> result = new ApiResultObject<HIS_EXP_MEDIMATE_USED>(null);
                if (param != null && param.ApiData != null)
                {
                    HisExpMedimateUsedManager mng = new HisExpMedimateUsedManager(param.CommonParam);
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
            ApiResultObject<HIS_EXP_MEDIMATE_USED> result = null;
            if (param != null && param.ApiData != null)
            {
                HisExpMedimateUsedManager mng = new HisExpMedimateUsedManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        } 


        [HttpPost]
        [ActionName("Used")]
        public ApiResult Used(ApiParam<List<HisExpMediMateUsedSDO>> param)
        {
            ApiResultObject<HisExpMediMateUsedResultSDO> result = new ApiResultObject<HisExpMediMateUsedResultSDO>(null);
            if (param != null && param.ApiData != null)
            {
                HisExpMedimateUsedManager mng = new HisExpMedimateUsedManager(param.CommonParam);
                result = mng.Used(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }
    }
}
