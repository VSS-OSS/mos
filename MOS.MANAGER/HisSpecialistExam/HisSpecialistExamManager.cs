using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using MOS.SDO;

namespace MOS.MANAGER.HisSpecialistExam
{
    public partial class HisSpecialistExamManager : BusinessBase
    {
        public HisSpecialistExamManager()
            : base()
        {

        }
        
        public HisSpecialistExamManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_SPECIALIST_EXAM>> Get(HisSpecialistExamFilterQuery filter)
        {
            ApiResultObject<List<HIS_SPECIALIST_EXAM>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_SPECIALIST_EXAM> resultData = null;
                if (valid)
                {
                    resultData = new HisSpecialistExamGet(param).Get(filter);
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
        public ApiResultObject<HIS_SPECIALIST_EXAM> Create(HIS_SPECIALIST_EXAM data)
        {
            ApiResultObject<HIS_SPECIALIST_EXAM> result = new ApiResultObject<HIS_SPECIALIST_EXAM>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SPECIALIST_EXAM resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisSpecialistExamCreate(param).Create(data);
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
        public ApiResultObject<HIS_SPECIALIST_EXAM> Update(HIS_SPECIALIST_EXAM data)
        {
            ApiResultObject<HIS_SPECIALIST_EXAM> result = new ApiResultObject<HIS_SPECIALIST_EXAM>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SPECIALIST_EXAM resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisSpecialistExamUpdate(param).Update(data);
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
        public ApiResultObject<HIS_SPECIALIST_EXAM> ChangeLock(long id)
        {
            ApiResultObject<HIS_SPECIALIST_EXAM> result = new ApiResultObject<HIS_SPECIALIST_EXAM>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SPECIALIST_EXAM resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSpecialistExamLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_SPECIALIST_EXAM> Lock(long id)
        {
            ApiResultObject<HIS_SPECIALIST_EXAM> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SPECIALIST_EXAM resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSpecialistExamLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_SPECIALIST_EXAM> Unlock(long id)
        {
            ApiResultObject<HIS_SPECIALIST_EXAM> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SPECIALIST_EXAM resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSpecialistExamLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisSpecialistExamTruncate(param).Truncate(id);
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
        public ApiResultObject<bool> MarkOperated(long id)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                bool resultData = false;
                if (valid)
                {
                    resultData = new HisSpecialistExamMarkOperated(param).MarkOperated(id);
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
        public ApiResultObject<HIS_SPECIALIST_EXAM> UnApproval(HIS_SPECIALIST_EXAM data)
        {
            ApiResultObject<HIS_SPECIALIST_EXAM> result = new ApiResultObject<HIS_SPECIALIST_EXAM>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SPECIALIST_EXAM resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSpecialistExamUpdate(param).UnApproval(data);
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
        public ApiResultObject<InviteConsultationResultSDO> InviteConsultation(InviteConsultationSDO data)
        {
            ApiResultObject<InviteConsultationResultSDO> result = new ApiResultObject<InviteConsultationResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                InviteConsultationResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSpecialistExamCreate(param).InviteConsultation(data, ref resultData);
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
