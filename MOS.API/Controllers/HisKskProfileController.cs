using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisKskProfile;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisKskProfileController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisKskProfileFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisKskProfileFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_KSK_PROFILE>> result = new ApiResultObject<List<HIS_KSK_PROFILE>>(null);
                if (param != null)
                {
                    HisKskProfileManager mng = new HisKskProfileManager(param.CommonParam);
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
        [ApiParamFilter(typeof(ApiParam<HisKskProfileFilterQuery>), "param")]
        [ActionName("GetFull")]
        public ApiResult GetFull(ApiParam<HisKskProfileFilterQuery> param)
        {
            try
            {
                ApiResultObject<HisKskProfileFullSDO> result = new ApiResultObject<HisKskProfileFullSDO>(null);
                if (param != null)
                {
                    HisKskProfileManager mng = new HisKskProfileManager(param.CommonParam);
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
        [ActionName("Create")]
        public ApiResult Create(ApiParam<HIS_KSK_PROFILE> param)
        {
            try
            {
                ApiResultObject<HIS_KSK_PROFILE> result = new ApiResultObject<HIS_KSK_PROFILE>(null);
                if (param != null)
                {
                    HisKskProfileManager mng = new HisKskProfileManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HIS_KSK_PROFILE> param)
        {
            try
            {
                ApiResultObject<HIS_KSK_PROFILE> result = new ApiResultObject<HIS_KSK_PROFILE>(null);
                if (param != null)
                {
                    HisKskProfileManager mng = new HisKskProfileManager(param.CommonParam);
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
                    HisKskProfileManager mng = new HisKskProfileManager(param.CommonParam);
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
                ApiResultObject<HIS_KSK_PROFILE> result = new ApiResultObject<HIS_KSK_PROFILE>(null);
                if (param != null && param.ApiData != null)
                {
                    HisKskProfileManager mng = new HisKskProfileManager(param.CommonParam);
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
            ApiResultObject<HIS_KSK_PROFILE> result = null;
            if (param != null && param.ApiData != null)
            {
                HisKskProfileManager mng = new HisKskProfileManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }

        [HttpPost]
        [ActionName("SaveExam")]
        public ApiResult SaveExam(ApiParam<HisKskProfileExamSDO> param)
        {
            try
            {
                ApiResultObject<HisKskProfileExamSDO> result = new ApiResultObject<HisKskProfileExamSDO>(null);
                if (param != null)
                {
                    HisKskProfileManager mng = new HisKskProfileManager(param.CommonParam);
                    result = mng.SaveExam(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        // Luu ket qua dong bo tung ho so KSK (client da day cong) vao HIS_KSK_PROFILE. Backend KHONG goi cong.
        // Nhan DANH SACH (batch), tham khao api/HisKskSync/SaveSyncResult.
        [HttpPost]
        [ActionName("SaveSyncResult")]
        public ApiResult SaveSyncResult(ApiParam<List<HIS_KSK_PROFILE>> param)
        {
            try
            {
                ApiResultObject<int> result = new ApiResultObject<int>(0);
                if (param != null)
                {
                    HisKskProfileManager mng = new HisKskProfileManager(param.CommonParam);
                    result = mng.SaveSyncResult(param.ApiData);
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
