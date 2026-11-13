using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisSpecialistExam;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisSpecialistExamController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisSpecialistExamFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisSpecialistExamFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_SPECIALIST_EXAM>> result = new ApiResultObject<List<HIS_SPECIALIST_EXAM>>(null);
                if (param != null)
                {
                    HisSpecialistExamManager mng = new HisSpecialistExamManager(param.CommonParam);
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
        public ApiResult Create(ApiParam<HIS_SPECIALIST_EXAM> param)
        {
            try
            {
                ApiResultObject<HIS_SPECIALIST_EXAM> result = new ApiResultObject<HIS_SPECIALIST_EXAM>(null);
                if (param != null)
                {
                    HisSpecialistExamManager mng = new HisSpecialistExamManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HIS_SPECIALIST_EXAM> param)
        {
            try
            {
                ApiResultObject<HIS_SPECIALIST_EXAM> result = new ApiResultObject<HIS_SPECIALIST_EXAM>(null);
                if (param != null)
                {
                    HisSpecialistExamManager mng = new HisSpecialistExamManager(param.CommonParam);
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
                    HisSpecialistExamManager mng = new HisSpecialistExamManager(param.CommonParam);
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
                ApiResultObject<HIS_SPECIALIST_EXAM> result = new ApiResultObject<HIS_SPECIALIST_EXAM>(null);
                if (param != null && param.ApiData != null)
                {
                    HisSpecialistExamManager mng = new HisSpecialistExamManager(param.CommonParam);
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
            ApiResultObject<HIS_SPECIALIST_EXAM> result = null;
            if (param != null && param.ApiData != null)
            {
                HisSpecialistExamManager mng = new HisSpecialistExamManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }

        [HttpPost]
        [ActionName("MarkOperated")]
        public ApiResult MarkOperated(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisSpecialistExamManager mng = new HisSpecialistExamManager(param.CommonParam);
                    result = mng.MarkOperated(param.ApiData);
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
        [ActionName("UnApproval")]
        public ApiResult UnApproval(ApiParam<HIS_SPECIALIST_EXAM> param)
        {
            try
            {
                ApiResultObject<HIS_SPECIALIST_EXAM> result = new ApiResultObject<HIS_SPECIALIST_EXAM>(null);
                if (param != null)
                {
                    HisSpecialistExamManager mng = new HisSpecialistExamManager(param.CommonParam);
                    result = mng.UnApproval(param.ApiData);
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
        [ActionName("InviteConsultation")]
        public ApiResult InviteConsultation(ApiParam<InviteConsultationSDO> param)
        {
            try
            {
                ApiResultObject<InviteConsultationResultSDO> result = new ApiResultObject<InviteConsultationResultSDO>(null);
                if (param != null)
                {
                    HisSpecialistExamManager mng = new HisSpecialistExamManager(param.CommonParam);
                    result = mng.InviteConsultation(param.ApiData);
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
