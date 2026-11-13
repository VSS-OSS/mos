using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisServiceExclusive;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
    public partial class HisServiceExclusiveController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisServiceExclusiveFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisServiceExclusiveFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_SERVICE_EXCLUSIVE>> result = new ApiResultObject<List<HIS_SERVICE_EXCLUSIVE>>(null);
                if (param != null)
                {
                    HisServiceExclusiveManager mng = new HisServiceExclusiveManager(param.CommonParam);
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
        public ApiResult Create(ApiParam<HIS_SERVICE_EXCLUSIVE> param)
        {
            try
            {
                ApiResultObject<HIS_SERVICE_EXCLUSIVE> result = new ApiResultObject<HIS_SERVICE_EXCLUSIVE>(null);
                if (param != null)
                {
                    HisServiceExclusiveManager mng = new HisServiceExclusiveManager(param.CommonParam);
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
        [ActionName("CreateList")]
        public ApiResult CreateList(ApiParam<List<HIS_SERVICE_EXCLUSIVE>> param)
        {
            try
            {
                ApiResultObject<List<HIS_SERVICE_EXCLUSIVE>> result = new ApiResultObject<List<HIS_SERVICE_EXCLUSIVE>>(null);
                if (param != null)
                {
                    HisServiceExclusiveManager mng = new HisServiceExclusiveManager(param.CommonParam);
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

        [HttpPost]
        [ActionName("Update")]
        public ApiResult Update(ApiParam<HIS_SERVICE_EXCLUSIVE> param)
        {
            try
            {
                ApiResultObject<HIS_SERVICE_EXCLUSIVE> result = new ApiResultObject<HIS_SERVICE_EXCLUSIVE>(null);
                if (param != null)
                {
                    HisServiceExclusiveManager mng = new HisServiceExclusiveManager(param.CommonParam);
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
        [ActionName("UpdateList")]
        public ApiResult UpdateList(ApiParam<List<HIS_SERVICE_EXCLUSIVE>> param)
        {
            try
            {
                ApiResultObject<List<HIS_SERVICE_EXCLUSIVE>> result = new ApiResultObject<List<HIS_SERVICE_EXCLUSIVE>>(null);
                if (param != null)
                {
                    HisServiceExclusiveManager mng = new HisServiceExclusiveManager(param.CommonParam);
                    result = mng.UpdateList(param.ApiData);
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
                    HisServiceExclusiveManager mng = new HisServiceExclusiveManager(param.CommonParam);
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
        [ActionName("DeleteList")]
        public ApiResult DeleteList(ApiParam<List<long>> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisServiceExclusiveManager mng = new HisServiceExclusiveManager(param.CommonParam);
                    result = mng.DeleteList(param.ApiData);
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
                ApiResultObject<HIS_SERVICE_EXCLUSIVE> result = new ApiResultObject<HIS_SERVICE_EXCLUSIVE>(null);
                if (param != null && param.ApiData != null)
                {
                    HisServiceExclusiveManager mng = new HisServiceExclusiveManager(param.CommonParam);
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
            ApiResultObject<HIS_SERVICE_EXCLUSIVE> result = null;
            if (param != null && param.ApiData != null)
            {
                HisServiceExclusiveManager mng = new HisServiceExclusiveManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }

        [HttpPost]
        [ActionName("Unlock")]
        public ApiResult Unlock(ApiParam<long> param)
        {
            ApiResultObject<HIS_SERVICE_EXCLUSIVE> result = null;
            if (param != null && param.ApiData != null)
            {
                HisServiceExclusiveManager mng = new HisServiceExclusiveManager(param.CommonParam);
                result = mng.Unlock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }
    }
}
