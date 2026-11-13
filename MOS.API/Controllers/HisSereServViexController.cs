using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisSereServViex;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisSereServViexController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisSereServViexFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisSereServViexFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_SERE_SERV_VIEX>> result = new ApiResultObject<List<HIS_SERE_SERV_VIEX>>(null);
                if (param != null)
                {
                    HisSereServViexManager mng = new HisSereServViexManager(param.CommonParam);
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

        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisSereServViexViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult GetView(ApiParam<HisSereServViexViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_SERE_SERV_VIEX>> result = new ApiResultObject<List<V_HIS_SERE_SERV_VIEX>>(null);
                if (param != null)
                {
                    HisSereServViexManager mng = new HisSereServViexManager(param.CommonParam);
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
        
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<HIS_SERE_SERV_VIEX> param)
        {
            try
            {
                ApiResultObject<HIS_SERE_SERV_VIEX> result = new ApiResultObject<HIS_SERE_SERV_VIEX>(null);
                if (param != null)
                {
                    HisSereServViexManager mng = new HisSereServViexManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HIS_SERE_SERV_VIEX> param)
        {
            try
            {
                ApiResultObject<HIS_SERE_SERV_VIEX> result = new ApiResultObject<HIS_SERE_SERV_VIEX>(null);
                if (param != null)
                {
                    HisSereServViexManager mng = new HisSereServViexManager(param.CommonParam);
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
                    HisSereServViexManager mng = new HisSereServViexManager(param.CommonParam);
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
                ApiResultObject<HIS_SERE_SERV_VIEX> result = new ApiResultObject<HIS_SERE_SERV_VIEX>(null);
                if (param != null && param.ApiData != null)
                {
                    HisSereServViexManager mng = new HisSereServViexManager(param.CommonParam);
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
            ApiResultObject<HIS_SERE_SERV_VIEX> result = null;
            if (param != null && param.ApiData != null)
            {
                HisSereServViexManager mng = new HisSereServViexManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }
    }
}
