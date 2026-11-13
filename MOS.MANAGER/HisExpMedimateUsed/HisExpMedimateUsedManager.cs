using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisExpMedimateUsed
{
    public partial class HisExpMedimateUsedManager : BusinessBase
    {
        public HisExpMedimateUsedManager()
            : base()
        {

        }
        
        public HisExpMedimateUsedManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_EXP_MEDIMATE_USED>> Get(HisExpMedimateUsedFilterQuery filter)
        {
            ApiResultObject<List<HIS_EXP_MEDIMATE_USED>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_EXP_MEDIMATE_USED> resultData = null;
                if (valid)
                {
                    resultData = new HisExpMedimateUsedGet(param).Get(filter);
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
        public ApiResultObject<HIS_EXP_MEDIMATE_USED> Create(HIS_EXP_MEDIMATE_USED data)
        {
            ApiResultObject<HIS_EXP_MEDIMATE_USED> result = new ApiResultObject<HIS_EXP_MEDIMATE_USED>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_EXP_MEDIMATE_USED resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisExpMedimateUsedCreate(param).Create(data);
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
        public ApiResultObject<HIS_EXP_MEDIMATE_USED> Update(HIS_EXP_MEDIMATE_USED data)
        {
            ApiResultObject<HIS_EXP_MEDIMATE_USED> result = new ApiResultObject<HIS_EXP_MEDIMATE_USED>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_EXP_MEDIMATE_USED resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisExpMedimateUsedUpdate(param).Update(data);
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
        public ApiResultObject<HIS_EXP_MEDIMATE_USED> ChangeLock(long id)
        {
            ApiResultObject<HIS_EXP_MEDIMATE_USED> result = new ApiResultObject<HIS_EXP_MEDIMATE_USED>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_EXP_MEDIMATE_USED resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisExpMedimateUsedLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_EXP_MEDIMATE_USED> Lock(long id)
        {
            ApiResultObject<HIS_EXP_MEDIMATE_USED> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_EXP_MEDIMATE_USED resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisExpMedimateUsedLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_EXP_MEDIMATE_USED> Unlock(long id)
        {
            ApiResultObject<HIS_EXP_MEDIMATE_USED> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_EXP_MEDIMATE_USED resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisExpMedimateUsedLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisExpMedimateUsedTruncate(param).Truncate(id);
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
        public ApiResultObject<HisExpMediMateUsedResultSDO> Used(List<HisExpMediMateUsedSDO> data)
        {
            ApiResultObject<HisExpMediMateUsedResultSDO> result = new ApiResultObject<HisExpMediMateUsedResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNullOrEmpty(data);
                HisExpMediMateUsedResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisExpMedimateUsedUsed(param).Run(data, ref resultData);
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
    }
}
