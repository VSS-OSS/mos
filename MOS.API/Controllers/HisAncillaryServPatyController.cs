using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisAncillaryServPaty;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisAncillaryServPatyController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisAncillaryServPatyFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisAncillaryServPatyFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_ANCILLARY_SERV_PATY>> result = new ApiResultObject<List<HIS_ANCILLARY_SERV_PATY>>(null);
                if (param != null)
                {
                    HisAncillaryServPatyManager mng = new HisAncillaryServPatyManager(param.CommonParam);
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
        public ApiResult Create(ApiParam<HIS_ANCILLARY_SERV_PATY> param)
        {
            try
            {
                ApiResultObject<HIS_ANCILLARY_SERV_PATY> result = new ApiResultObject<HIS_ANCILLARY_SERV_PATY>(null);
                if (param != null)
                {
                    HisAncillaryServPatyManager mng = new HisAncillaryServPatyManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HIS_ANCILLARY_SERV_PATY> param)
        {
            try
            {
                ApiResultObject<HIS_ANCILLARY_SERV_PATY> result = new ApiResultObject<HIS_ANCILLARY_SERV_PATY>(null);
                if (param != null)
                {
                    HisAncillaryServPatyManager mng = new HisAncillaryServPatyManager(param.CommonParam);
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
                    HisAncillaryServPatyManager mng = new HisAncillaryServPatyManager(param.CommonParam);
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
                ApiResultObject<HIS_ANCILLARY_SERV_PATY> result = new ApiResultObject<HIS_ANCILLARY_SERV_PATY>(null);
                if (param != null && param.ApiData != null)
                {
                    HisAncillaryServPatyManager mng = new HisAncillaryServPatyManager(param.CommonParam);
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
            ApiResultObject<HIS_ANCILLARY_SERV_PATY> result = null;
            if (param != null && param.ApiData != null)
            {
                HisAncillaryServPatyManager mng = new HisAncillaryServPatyManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }
    }
}
