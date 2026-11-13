using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisStockDataError;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisStockDataErrorController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisStockDataErrorFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisStockDataErrorFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_STOCK_DATA_ERROR>> result = new ApiResultObject<List<HIS_STOCK_DATA_ERROR>>(null);
                if (param != null)
                {
                    HisStockDataErrorManager mng = new HisStockDataErrorManager(param.CommonParam);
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
        public ApiResult Create(ApiParam<HIS_STOCK_DATA_ERROR> param)
        {
            try
            {
                ApiResultObject<HIS_STOCK_DATA_ERROR> result = new ApiResultObject<HIS_STOCK_DATA_ERROR>(null);
                if (param != null)
                {
                    HisStockDataErrorManager mng = new HisStockDataErrorManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HIS_STOCK_DATA_ERROR> param)
        {
            try
            {
                ApiResultObject<HIS_STOCK_DATA_ERROR> result = new ApiResultObject<HIS_STOCK_DATA_ERROR>(null);
                if (param != null)
                {
                    HisStockDataErrorManager mng = new HisStockDataErrorManager(param.CommonParam);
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
                    HisStockDataErrorManager mng = new HisStockDataErrorManager(param.CommonParam);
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
                ApiResultObject<HIS_STOCK_DATA_ERROR> result = new ApiResultObject<HIS_STOCK_DATA_ERROR>(null);
                if (param != null && param.ApiData != null)
                {
                    HisStockDataErrorManager mng = new HisStockDataErrorManager(param.CommonParam);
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
            ApiResultObject<HIS_STOCK_DATA_ERROR> result = null;
            if (param != null && param.ApiData != null)
            {
                HisStockDataErrorManager mng = new HisStockDataErrorManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }

        [HttpPost]
        [ActionName("IsProcessed")]
        public ApiResult IsProcessed(ApiParam<long> param)
        {
            ApiResultObject<HIS_STOCK_DATA_ERROR> result = null;
            if (param != null && param.ApiData != null)
            {
                HisStockDataErrorManager mng = new HisStockDataErrorManager(param.CommonParam);
                result = mng.IsProcessed(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }

        [HttpPost]
        [ActionName("IsUnprocessed")]
        public ApiResult IsUnprocessed(ApiParam<long> param)
        {
            ApiResultObject<HIS_STOCK_DATA_ERROR> result = null;
            if (param != null && param.ApiData != null)
            {
                HisStockDataErrorManager mng = new HisStockDataErrorManager(param.CommonParam);
                result = mng.IsUnprocessed(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }

        [HttpPost]
        [ActionName("Scan")]
        public ApiResult Scan()
        {
            ApiResultObject<bool> result = null;
            CommonParam CommonParam = new CommonParam();
            HisStockDataErrorManager mng = new HisStockDataErrorManager(CommonParam);
            result = mng.Scan();
            
            return new ApiResult(result, this.ActionContext);
        }
    }
}
