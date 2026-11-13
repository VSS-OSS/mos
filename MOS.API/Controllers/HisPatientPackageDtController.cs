using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisPatientPackageDt;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisPatientPackageDtController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisPatientPackageDtFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisPatientPackageDtFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_PATIENT_PACKAGE_DT>> result = new ApiResultObject<List<HIS_PATIENT_PACKAGE_DT>>(null);
                if (param != null)
                {
                    HisPatientPackageDtManager mng = new HisPatientPackageDtManager(param.CommonParam);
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
        public ApiResult Create(ApiParam<HIS_PATIENT_PACKAGE_DT> param)
        {
            try
            {
                ApiResultObject<HIS_PATIENT_PACKAGE_DT> result = new ApiResultObject<HIS_PATIENT_PACKAGE_DT>(null);
                if (param != null)
                {
                    HisPatientPackageDtManager mng = new HisPatientPackageDtManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HIS_PATIENT_PACKAGE_DT> param)
        {
            try
            {
                ApiResultObject<HIS_PATIENT_PACKAGE_DT> result = new ApiResultObject<HIS_PATIENT_PACKAGE_DT>(null);
                if (param != null)
                {
                    HisPatientPackageDtManager mng = new HisPatientPackageDtManager(param.CommonParam);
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
                    HisPatientPackageDtManager mng = new HisPatientPackageDtManager(param.CommonParam);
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
                ApiResultObject<HIS_PATIENT_PACKAGE_DT> result = new ApiResultObject<HIS_PATIENT_PACKAGE_DT>(null);
                if (param != null && param.ApiData != null)
                {
                    HisPatientPackageDtManager mng = new HisPatientPackageDtManager(param.CommonParam);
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
            ApiResultObject<HIS_PATIENT_PACKAGE_DT> result = null;
            if (param != null && param.ApiData != null)
            {
                HisPatientPackageDtManager mng = new HisPatientPackageDtManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }
    }
}
