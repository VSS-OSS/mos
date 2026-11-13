using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMachineInspection
{
    public partial class HisMachineInspectionManager : BusinessBase
    {
        public HisMachineInspectionManager()
            : base()
        {

        }
        
        public HisMachineInspectionManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_MACHINE_INSPECTION>> Get(HisMachineInspectionFilterQuery filter)
        {
            ApiResultObject<List<HIS_MACHINE_INSPECTION>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_MACHINE_INSPECTION> resultData = null;
                if (valid)
                {
                    resultData = new HisMachineInspectionGet(param).Get(filter);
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
        public ApiResultObject<HIS_MACHINE_INSPECTION> Create(HIS_MACHINE_INSPECTION data)
        {
            ApiResultObject<HIS_MACHINE_INSPECTION> result = new ApiResultObject<HIS_MACHINE_INSPECTION>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_MACHINE_INSPECTION resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisMachineInspectionCreate(param).Create(data);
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
        public ApiResultObject<HIS_MACHINE_INSPECTION> Update(HIS_MACHINE_INSPECTION data)
        {
            ApiResultObject<HIS_MACHINE_INSPECTION> result = new ApiResultObject<HIS_MACHINE_INSPECTION>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_MACHINE_INSPECTION resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisMachineInspectionUpdate(param).Update(data);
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
        public ApiResultObject<HIS_MACHINE_INSPECTION> ChangeLock(long id)
        {
            ApiResultObject<HIS_MACHINE_INSPECTION> result = new ApiResultObject<HIS_MACHINE_INSPECTION>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_MACHINE_INSPECTION resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisMachineInspectionLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_MACHINE_INSPECTION> Lock(long id)
        {
            ApiResultObject<HIS_MACHINE_INSPECTION> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_MACHINE_INSPECTION resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisMachineInspectionLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_MACHINE_INSPECTION> Unlock(long id)
        {
            ApiResultObject<HIS_MACHINE_INSPECTION> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_MACHINE_INSPECTION resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisMachineInspectionLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisMachineInspectionTruncate(param).Truncate(id);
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
