using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPharmacology
{
    public partial class HisPharmacologyManager : BusinessBase
    {
        public HisPharmacologyManager()
            : base()
        {

        }
        
        public HisPharmacologyManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_PHARMACOLOGY>> Get(HisPharmacologyFilterQuery filter)
        {
            ApiResultObject<List<HIS_PHARMACOLOGY>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_PHARMACOLOGY> resultData = null;
                if (valid)
                {
                    resultData = new HisPharmacologyGet(param).Get(filter);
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
        public ApiResultObject<HIS_PHARMACOLOGY> Create(HIS_PHARMACOLOGY data)
        {
            ApiResultObject<HIS_PHARMACOLOGY> result = new ApiResultObject<HIS_PHARMACOLOGY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_PHARMACOLOGY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisPharmacologyCreate(param).Create(data);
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
        public ApiResultObject<HIS_PHARMACOLOGY> Update(HIS_PHARMACOLOGY data)
        {
            ApiResultObject<HIS_PHARMACOLOGY> result = new ApiResultObject<HIS_PHARMACOLOGY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_PHARMACOLOGY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisPharmacologyUpdate(param).Update(data);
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
        public ApiResultObject<HIS_PHARMACOLOGY> ChangeLock(long id)
        {
            ApiResultObject<HIS_PHARMACOLOGY> result = new ApiResultObject<HIS_PHARMACOLOGY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PHARMACOLOGY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPharmacologyLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_PHARMACOLOGY> Lock(long id)
        {
            ApiResultObject<HIS_PHARMACOLOGY> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PHARMACOLOGY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPharmacologyLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_PHARMACOLOGY> Unlock(long id)
        {
            ApiResultObject<HIS_PHARMACOLOGY> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PHARMACOLOGY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPharmacologyLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisPharmacologyTruncate(param).Truncate(id);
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
