using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisStockDataError
{
    public partial class HisStockDataErrorManager : BusinessBase
    {
        public HisStockDataErrorManager()
            : base()
        {

        }
        
        public HisStockDataErrorManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_STOCK_DATA_ERROR>> Get(HisStockDataErrorFilterQuery filter)
        {
            ApiResultObject<List<HIS_STOCK_DATA_ERROR>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_STOCK_DATA_ERROR> resultData = null;
                if (valid)
                {
                    resultData = new HisStockDataErrorGet(param).Get(filter);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

		[Logger]
        public ApiResultObject<HIS_STOCK_DATA_ERROR> Create(HIS_STOCK_DATA_ERROR data)
        {
            ApiResultObject<HIS_STOCK_DATA_ERROR> result = new ApiResultObject<HIS_STOCK_DATA_ERROR>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_STOCK_DATA_ERROR resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisStockDataErrorCreate(param).Create(data);
                    resultData = isSuccess ? data : null;
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

		[Logger]
        public ApiResultObject<HIS_STOCK_DATA_ERROR> Update(HIS_STOCK_DATA_ERROR data)
        {
            ApiResultObject<HIS_STOCK_DATA_ERROR> result = new ApiResultObject<HIS_STOCK_DATA_ERROR>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_STOCK_DATA_ERROR resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisStockDataErrorUpdate(param).Update(data);
                    resultData = isSuccess ? data : null;
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            
            return result;
        }

		[Logger]
        public ApiResultObject<HIS_STOCK_DATA_ERROR> ChangeLock(long id)
        {
            ApiResultObject<HIS_STOCK_DATA_ERROR> result = new ApiResultObject<HIS_STOCK_DATA_ERROR>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_STOCK_DATA_ERROR resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisStockDataErrorLock(param).ChangeLock(id, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            
            return result;
        }
		
		[Logger]
        public ApiResultObject<HIS_STOCK_DATA_ERROR> Lock(long id)
        {
            ApiResultObject<HIS_STOCK_DATA_ERROR> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_STOCK_DATA_ERROR resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisStockDataErrorLock(param).Lock(id, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<HIS_STOCK_DATA_ERROR> IsProcessed(long id)
        {
            ApiResultObject<HIS_STOCK_DATA_ERROR> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_STOCK_DATA_ERROR resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisStockDataErrorProcessed(param).IsProcessed(id, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

         [Logger]
        public ApiResultObject<HIS_STOCK_DATA_ERROR> IsUnprocessed(long id)
        {
            ApiResultObject<HIS_STOCK_DATA_ERROR> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_STOCK_DATA_ERROR resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisStockDataErrorProcessed(param).IsUnprocessed(id, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        
		[Logger]
        public ApiResultObject<HIS_STOCK_DATA_ERROR> Unlock(long id)
        {
            ApiResultObject<HIS_STOCK_DATA_ERROR> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_STOCK_DATA_ERROR resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisStockDataErrorLock(param).Unlock(id, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

		[Logger]
        public ApiResultObject<bool> Delete(long id)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                bool resultData = false;
                if (valid)
                {
                    resultData = new HisStockDataErrorTruncate(param).Truncate(id);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            
            return result;
        }

        [Logger]
        public ApiResultObject<List<V_HIS_STOCK_DATA_ERROR>> GetView(HisStockDataErrorViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_STOCK_DATA_ERROR>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_STOCK_DATA_ERROR> resultData = null;
                if (valid)
                {
                    resultData = new HisStockDataErrorGet(param).GetView(filter);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<bool> Scan()
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                bool resultData = false;
                if (valid)
                {
                    resultData = new HisStockDataErrorProcessed(param).Scan();
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }
    }
}
