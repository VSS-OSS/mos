using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisEcdsDiseaseCase
{
    public partial class HisEcdsDiseaseCaseManager : BusinessBase
    {
        public HisEcdsDiseaseCaseManager()
            : base()
        {

        }
        
        public HisEcdsDiseaseCaseManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_ECDS_DISEASE_CASE>> Get(HisEcdsDiseaseCaseFilterQuery filter)
        {
            ApiResultObject<List<HIS_ECDS_DISEASE_CASE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_ECDS_DISEASE_CASE> resultData = null;
                if (valid)
                {
                    resultData = new HisEcdsDiseaseCaseGet(param).Get(filter);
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
        public ApiResultObject<HIS_ECDS_DISEASE_CASE> Create(HIS_ECDS_DISEASE_CASE data)
        {
            ApiResultObject<HIS_ECDS_DISEASE_CASE> result = new ApiResultObject<HIS_ECDS_DISEASE_CASE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_ECDS_DISEASE_CASE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisEcdsDiseaseCaseCreate(param).Create(data);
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
        public ApiResultObject<HIS_ECDS_DISEASE_CASE> Update(HIS_ECDS_DISEASE_CASE data)
        {
            ApiResultObject<HIS_ECDS_DISEASE_CASE> result = new ApiResultObject<HIS_ECDS_DISEASE_CASE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_ECDS_DISEASE_CASE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisEcdsDiseaseCaseUpdate(param).Update(data);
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
        public ApiResultObject<bool> UpdatePushResultList(List<HisEcdsPushResultSDO> data)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);

            if (!IsNotNull(param) || !IsNotNullOrEmpty(data) || data.Exists(o => o.ID <= 0))
            {
                return this.PackSingleResult(false);
            }

            try
            {
                bool isSuccess = new HisEcdsDiseaseCasePushResultUpdate(param).Run(data);
                result = this.PackSingleResult(isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

		[Logger]
        public ApiResultObject<HIS_ECDS_DISEASE_CASE> ChangeLock(long id)
        {
            ApiResultObject<HIS_ECDS_DISEASE_CASE> result = new ApiResultObject<HIS_ECDS_DISEASE_CASE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_ECDS_DISEASE_CASE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisEcdsDiseaseCaseLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_ECDS_DISEASE_CASE> Lock(long id)
        {
            ApiResultObject<HIS_ECDS_DISEASE_CASE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_ECDS_DISEASE_CASE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisEcdsDiseaseCaseLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_ECDS_DISEASE_CASE> Unlock(long id)
        {
            ApiResultObject<HIS_ECDS_DISEASE_CASE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_ECDS_DISEASE_CASE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisEcdsDiseaseCaseLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisEcdsDiseaseCaseTruncate(param).Truncate(id);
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
