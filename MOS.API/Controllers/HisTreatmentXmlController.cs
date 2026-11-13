using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisTreatmentXml;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisTreatmentXmlController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisTreatmentXmlFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisTreatmentXmlFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT_XML>> result = new ApiResultObject<List<HIS_TREATMENT_XML>>(null);
                if (param != null)
                {
                    HisTreatmentXmlManager mng = new HisTreatmentXmlManager(param.CommonParam);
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
        public ApiResult Create(ApiParam<HIS_TREATMENT_XML> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT_XML> result = new ApiResultObject<HIS_TREATMENT_XML>(null);
                if (param != null)
                {
                    HisTreatmentXmlManager mng = new HisTreatmentXmlManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HIS_TREATMENT_XML> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT_XML> result = new ApiResultObject<HIS_TREATMENT_XML>(null);
                if (param != null)
                {
                    HisTreatmentXmlManager mng = new HisTreatmentXmlManager(param.CommonParam);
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
                    HisTreatmentXmlManager mng = new HisTreatmentXmlManager(param.CommonParam);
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
                ApiResultObject<HIS_TREATMENT_XML> result = new ApiResultObject<HIS_TREATMENT_XML>(null);
                if (param != null && param.ApiData != null)
                {
                    HisTreatmentXmlManager mng = new HisTreatmentXmlManager(param.CommonParam);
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
            ApiResultObject<HIS_TREATMENT_XML> result = null;
            if (param != null && param.ApiData != null)
            {
                HisTreatmentXmlManager mng = new HisTreatmentXmlManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }

        [HttpPost]
        [ActionName("UpdateXmlInfo")]
        public ApiResult UpdateXmlInfo(ApiParam<List<UpdateXmlInfoSDO>> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentXmlManager mng = new HisTreatmentXmlManager(param.CommonParam);
                    result = mng.UpdateXmlInfo(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }
    }
}
