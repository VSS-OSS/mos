using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisPatientPackage;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisPatientPackageController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisPatientPackageFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisPatientPackageFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_PATIENT_PACKAGE>> result = new ApiResultObject<List<HIS_PATIENT_PACKAGE>>(null);
                if (param != null)
                {
                    HisPatientPackageManager mng = new HisPatientPackageManager(param.CommonParam);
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
        public ApiResult Create(ApiParam<HIS_PATIENT_PACKAGE> param)
        {
            try
            {
                ApiResultObject<HIS_PATIENT_PACKAGE> result = new ApiResultObject<HIS_PATIENT_PACKAGE>(null);
                if (param != null)
                {
                    HisPatientPackageManager mng = new HisPatientPackageManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HIS_PATIENT_PACKAGE> param)
        {
            try
            {
                ApiResultObject<HIS_PATIENT_PACKAGE> result = new ApiResultObject<HIS_PATIENT_PACKAGE>(null);
                if (param != null)
                {
                    HisPatientPackageManager mng = new HisPatientPackageManager(param.CommonParam);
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
        [ActionName("CreateSdo")]
        public ApiResult CreateSdo(ApiParam<PatientPackageCreateSDO> param)
        {
            try
            {
                ApiResultObject<PatientPackageResultSDO> result = new ApiResultObject<PatientPackageResultSDO>(null);
                if (param != null)
                {
                    HisPatientPackageManager mng = new HisPatientPackageManager(param.CommonParam);
                    result = mng.CreateSdo(param.ApiData);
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
        [ActionName("UpdateSdo")]
        public ApiResult UpdateSdo(ApiParam<PatientPackageUpdateSDO> param)
        {
            try
            {
                ApiResultObject<PatientPackageResultSDO> result = new ApiResultObject<PatientPackageResultSDO>(null);
                if (param != null)
                {
                    HisPatientPackageManager mng = new HisPatientPackageManager(param.CommonParam);
                    result = mng.UpdateSdo(param.ApiData);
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
                    HisPatientPackageManager mng = new HisPatientPackageManager(param.CommonParam);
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
        public ApiResult ChangeLock(ApiParam<HIS_PATIENT_PACKAGE> param)
        {
            try
            {
                ApiResultObject<HIS_PATIENT_PACKAGE> result = new ApiResultObject<HIS_PATIENT_PACKAGE>(null);
                if (param != null && param.ApiData != null)
                {
                    HisPatientPackageManager mng = new HisPatientPackageManager(param.CommonParam);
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
            ApiResultObject<HIS_PATIENT_PACKAGE> result = null;
            if (param != null && param.ApiData != null)
            {
                HisPatientPackageManager mng = new HisPatientPackageManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }
    }
}
