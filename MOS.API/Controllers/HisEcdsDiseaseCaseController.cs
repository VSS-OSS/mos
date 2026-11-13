using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisEcdsDiseaseCase;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisEcdsDiseaseCaseController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisEcdsDiseaseCaseFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisEcdsDiseaseCaseFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_ECDS_DISEASE_CASE>> result = new ApiResultObject<List<HIS_ECDS_DISEASE_CASE>>(null);
                if (param != null)
                {
                    HisEcdsDiseaseCaseManager mng = new HisEcdsDiseaseCaseManager(param.CommonParam);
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
        public ApiResult Create(ApiParam<HIS_ECDS_DISEASE_CASE> param)
        {
            try
            {
                ApiResultObject<HIS_ECDS_DISEASE_CASE> result = new ApiResultObject<HIS_ECDS_DISEASE_CASE>(null);
                if (param != null)
                {
                    HisEcdsDiseaseCaseManager mng = new HisEcdsDiseaseCaseManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HIS_ECDS_DISEASE_CASE> param)
        {
            try
            {
                ApiResultObject<HIS_ECDS_DISEASE_CASE> result = new ApiResultObject<HIS_ECDS_DISEASE_CASE>(null);
                if (param != null)
                {
                    HisEcdsDiseaseCaseManager mng = new HisEcdsDiseaseCaseManager(param.CommonParam);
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

        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisEcdsDiseaseCaseViewFilterQuery>), "param")]
        [ActionName("GetFull")]
        public ApiResult GetFull(ApiParam<HisEcdsDiseaseCaseViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HisEcdsDiseaseCaseFullSDO>> result = new ApiResultObject<List<HisEcdsDiseaseCaseFullSDO>>(null);
                if (param != null)
                {
                    HisEcdsDiseaseCaseManager mng = new HisEcdsDiseaseCaseManager(param.CommonParam);
                    result = mng.GetFull(param.ApiData);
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
        [ActionName("UpdatePushResultList")]
        public ApiResult UpdatePushResultList(ApiParam<List<HisEcdsPushResultSDO>> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisEcdsDiseaseCaseManager mng = new HisEcdsDiseaseCaseManager(param.CommonParam);
                    result = mng.UpdatePushResultList(param.ApiData);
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
                    HisEcdsDiseaseCaseManager mng = new HisEcdsDiseaseCaseManager(param.CommonParam);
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
                ApiResultObject<HIS_ECDS_DISEASE_CASE> result = new ApiResultObject<HIS_ECDS_DISEASE_CASE>(null);
                if (param != null && param.ApiData != null)
                {
                    HisEcdsDiseaseCaseManager mng = new HisEcdsDiseaseCaseManager(param.CommonParam);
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
            ApiResultObject<HIS_ECDS_DISEASE_CASE> result = null;
            if (param != null && param.ApiData != null)
            {
                HisEcdsDiseaseCaseManager mng = new HisEcdsDiseaseCaseManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }
    }
}
