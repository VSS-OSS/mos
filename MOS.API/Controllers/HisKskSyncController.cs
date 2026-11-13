using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisKskSync;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisKskSyncController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisKskSyncFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisKskSyncFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_KSK_SYNC>> result = new ApiResultObject<List<HIS_KSK_SYNC>>(null);
                if (param != null)
                {
                    HisKskSyncManager mng = new HisKskSyncManager(param.CommonParam);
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

        // Lay du lieu tong hop cua ho so KSK (tat ca cac bang lien quan, tru V_HIS_BABY)
        // Loc theo SERVICE_REQ_ID/SERVICE_REQ_IDs hoac TREATMENT_ID/TREATMENT_IDs
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisKskDataFilterQuery>), "param")]
        [ActionName("GetKskData")]
        public ApiResult GetKskData(ApiParam<HisKskDataFilterQuery> param)
        {
            try
            {
                ApiResultObject<HisKskDataSDO> result = new ApiResultObject<HisKskDataSDO>(null);
                if (param != null)
                {
                    HisKskSyncManager mng = new HisKskSyncManager(param.CommonParam);
                    result = mng.GetKskData(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        // 3.2.1 - Lay danh sach KSK da ket luan (co loc) tu V_HIS_KSK_SYNC + trang thai day
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisKskSyncViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult GetView(ApiParam<HisKskSyncViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_KSK_SYNC>> result = new ApiResultObject<List<V_HIS_KSK_SYNC>>(null);
                if (param != null)
                {
                    HisKskSyncManager mng = new HisKskSyncManager(param.CommonParam);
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

        // 3.2.2 - Luu ket qua dong bo tung ho so (client da day cong) vao HIS_KSK_SYNC. Backend KHONG goi cong.
        [HttpPost]
        [ActionName("SaveSyncResult")]
        public ApiResult SaveSyncResult(ApiParam<List<HIS_KSK_SYNC>> param)
        {
            try
            {
                ApiResultObject<int> result = new ApiResultObject<int>(0);
                if (param != null)
                {
                    HisKskSyncManager mng = new HisKskSyncManager(param.CommonParam);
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
        
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<HIS_KSK_SYNC> param)
        {
            try
            {
                ApiResultObject<HIS_KSK_SYNC> result = new ApiResultObject<HIS_KSK_SYNC>(null);
                if (param != null)
                {
                    HisKskSyncManager mng = new HisKskSyncManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HIS_KSK_SYNC> param)
        {
            try
            {
                ApiResultObject<HIS_KSK_SYNC> result = new ApiResultObject<HIS_KSK_SYNC>(null);
                if (param != null)
                {
                    HisKskSyncManager mng = new HisKskSyncManager(param.CommonParam);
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
                    HisKskSyncManager mng = new HisKskSyncManager(param.CommonParam);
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
                ApiResultObject<HIS_KSK_SYNC> result = new ApiResultObject<HIS_KSK_SYNC>(null);
                if (param != null && param.ApiData != null)
                {
                    HisKskSyncManager mng = new HisKskSyncManager(param.CommonParam);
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
            ApiResultObject<HIS_KSK_SYNC> result = null;
            if (param != null && param.ApiData != null)
            {
                HisKskSyncManager mng = new HisKskSyncManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }
    }
}
