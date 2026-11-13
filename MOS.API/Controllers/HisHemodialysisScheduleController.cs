using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisHemodialysisSchedule;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisHemodialysisScheduleController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisHemodialysisScheduleFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisHemodialysisScheduleFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_HEMODIALYSIS_SCHEDULE>> result = new ApiResultObject<List<HIS_HEMODIALYSIS_SCHEDULE>>(null);
                if (param != null)
                {
                    HisHemodialysisScheduleManager mng = new HisHemodialysisScheduleManager(param.CommonParam);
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
        public ApiResult Create(ApiParam<HIS_HEMODIALYSIS_SCHEDULE> param)
        {
            try
            {
                ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE> result = new ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE>(null);
                if (param != null)
                {
                    HisHemodialysisScheduleManager mng = new HisHemodialysisScheduleManager(param.CommonParam);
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
        public ApiResult CreateList(ApiParam<List<HIS_HEMODIALYSIS_SCHEDULE>> param)
        {
            try
            {
                ApiResultObject<HisHemodialysisScheduleSaveResultSDO> result = new ApiResultObject<HisHemodialysisScheduleSaveResultSDO>(null);
                if (param != null)
                {
                    HisHemodialysisScheduleManager mng = new HisHemodialysisScheduleManager(param.CommonParam);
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
        [ActionName("CopySchedule")]
        public ApiResult CopySchedule(ApiParam<HisHemodialysisScheduleCopySDO> param)
        {
            try
            {
                ApiResultObject<HisHemodialysisScheduleSaveResultSDO> result = new ApiResultObject<HisHemodialysisScheduleSaveResultSDO>(null);
                if (param != null)
                {
                    HisHemodialysisScheduleManager mng = new HisHemodialysisScheduleManager(param.CommonParam);
                    result = mng.CopySchedule(param.ApiData);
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
        public ApiResult Update(ApiParam<HIS_HEMODIALYSIS_SCHEDULE> param)
        {
            try
            {
                ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE> result = new ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE>(null);
                if (param != null)
                {
                    HisHemodialysisScheduleManager mng = new HisHemodialysisScheduleManager(param.CommonParam);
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
                    HisHemodialysisScheduleManager mng = new HisHemodialysisScheduleManager(param.CommonParam);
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
                ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE> result = new ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE>(null);
                if (param != null && param.ApiData != null)
                {
                    HisHemodialysisScheduleManager mng = new HisHemodialysisScheduleManager(param.CommonParam);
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
            ApiResultObject<HIS_HEMODIALYSIS_SCHEDULE> result = null;
            if (param != null && param.ApiData != null)
            {
                HisHemodialysisScheduleManager mng = new HisHemodialysisScheduleManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }
    }
}
