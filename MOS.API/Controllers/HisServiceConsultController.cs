using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisServiceConsult;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisServiceConsultController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisServiceConsultFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisServiceConsultFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_SERVICE_CONSULT>> result = new ApiResultObject<List<HIS_SERVICE_CONSULT>>(null);
                if (param != null)
                {
                    HisServiceConsultManager mng = new HisServiceConsultManager(param.CommonParam);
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
        [ActionName("GetByTreatment")]
        public ApiResult GetByTreatment(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<HisServiceConsultSDO> result = new ApiResultObject<HisServiceConsultSDO>(null);
                if (param != null)
                {
                    HisServiceConsultManager mng = new HisServiceConsultManager(param.CommonParam);
                    result = mng.GetByTreatment(param.ApiData);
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
        public ApiResult Create(ApiParam<HIS_SERVICE_CONSULT> param)
        {
            try
            {
                ApiResultObject<HIS_SERVICE_CONSULT> result = new ApiResultObject<HIS_SERVICE_CONSULT>(null);
                if (param != null)
                {
                    HisServiceConsultManager mng = new HisServiceConsultManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HIS_SERVICE_CONSULT> param)
        {
            try
            {
                ApiResultObject<HIS_SERVICE_CONSULT> result = new ApiResultObject<HIS_SERVICE_CONSULT>(null);
                if (param != null)
                {
                    HisServiceConsultManager mng = new HisServiceConsultManager(param.CommonParam);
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
                    HisServiceConsultManager mng = new HisServiceConsultManager(param.CommonParam);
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
                ApiResultObject<HIS_SERVICE_CONSULT> result = new ApiResultObject<HIS_SERVICE_CONSULT>(null);
                if (param != null && param.ApiData != null)
                {
                    HisServiceConsultManager mng = new HisServiceConsultManager(param.CommonParam);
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
            ApiResultObject<HIS_SERVICE_CONSULT> result = null;
            if (param != null && param.ApiData != null)
            {
                HisServiceConsultManager mng = new HisServiceConsultManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }
    }
}
