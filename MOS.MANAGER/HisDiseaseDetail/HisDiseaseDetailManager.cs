using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDiseaseDetail
{
    public partial class HisDiseaseDetailManager : BusinessBase
    {
        public HisDiseaseDetailManager()
            : base()
        {

        }
        
        public HisDiseaseDetailManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_DISEASE_DETAIL>> Get(HisDiseaseDetailFilterQuery filter)
        {
            ApiResultObject<List<HIS_DISEASE_DETAIL>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_DISEASE_DETAIL> resultData = null;
                if (valid)
                {
                    resultData = new HisDiseaseDetailGet(param).Get(filter);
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
        public ApiResultObject<HIS_DISEASE_DETAIL> Create(HIS_DISEASE_DETAIL data)
        {
            ApiResultObject<HIS_DISEASE_DETAIL> result = new ApiResultObject<HIS_DISEASE_DETAIL>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_DISEASE_DETAIL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisDiseaseDetailCreate(param).Create(data);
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
        public ApiResultObject<HIS_DISEASE_DETAIL> Update(HIS_DISEASE_DETAIL data)
        {
            ApiResultObject<HIS_DISEASE_DETAIL> result = new ApiResultObject<HIS_DISEASE_DETAIL>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_DISEASE_DETAIL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisDiseaseDetailUpdate(param).Update(data);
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
        public ApiResultObject<HIS_DISEASE_DETAIL> ChangeLock(long id)
        {
            ApiResultObject<HIS_DISEASE_DETAIL> result = new ApiResultObject<HIS_DISEASE_DETAIL>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_DISEASE_DETAIL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisDiseaseDetailLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_DISEASE_DETAIL> Lock(long id)
        {
            ApiResultObject<HIS_DISEASE_DETAIL> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_DISEASE_DETAIL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisDiseaseDetailLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_DISEASE_DETAIL> Unlock(long id)
        {
            ApiResultObject<HIS_DISEASE_DETAIL> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_DISEASE_DETAIL resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisDiseaseDetailLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisDiseaseDetailTruncate(param).Truncate(id);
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
