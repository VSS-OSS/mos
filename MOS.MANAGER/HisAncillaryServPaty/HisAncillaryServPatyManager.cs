using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAncillaryServPaty
{
    public partial class HisAncillaryServPatyManager : BusinessBase
    {
        public HisAncillaryServPatyManager()
            : base()
        {

        }
        
        public HisAncillaryServPatyManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_ANCILLARY_SERV_PATY>> Get(HisAncillaryServPatyFilterQuery filter)
        {
            ApiResultObject<List<HIS_ANCILLARY_SERV_PATY>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_ANCILLARY_SERV_PATY> resultData = null;
                if (valid)
                {
                    resultData = new HisAncillaryServPatyGet(param).Get(filter);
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
        public ApiResultObject<HIS_ANCILLARY_SERV_PATY> Create(HIS_ANCILLARY_SERV_PATY data)
        {
            ApiResultObject<HIS_ANCILLARY_SERV_PATY> result = new ApiResultObject<HIS_ANCILLARY_SERV_PATY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_ANCILLARY_SERV_PATY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisAncillaryServPatyCreate(param).Create(data);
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
        public ApiResultObject<HIS_ANCILLARY_SERV_PATY> Update(HIS_ANCILLARY_SERV_PATY data)
        {
            ApiResultObject<HIS_ANCILLARY_SERV_PATY> result = new ApiResultObject<HIS_ANCILLARY_SERV_PATY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_ANCILLARY_SERV_PATY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisAncillaryServPatyUpdate(param).Update(data);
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
        public ApiResultObject<HIS_ANCILLARY_SERV_PATY> ChangeLock(long id)
        {
            ApiResultObject<HIS_ANCILLARY_SERV_PATY> result = new ApiResultObject<HIS_ANCILLARY_SERV_PATY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_ANCILLARY_SERV_PATY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAncillaryServPatyLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_ANCILLARY_SERV_PATY> Lock(long id)
        {
            ApiResultObject<HIS_ANCILLARY_SERV_PATY> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_ANCILLARY_SERV_PATY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAncillaryServPatyLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_ANCILLARY_SERV_PATY> Unlock(long id)
        {
            ApiResultObject<HIS_ANCILLARY_SERV_PATY> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_ANCILLARY_SERV_PATY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAncillaryServPatyLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisAncillaryServPatyTruncate(param).Truncate(id);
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
