using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisTreatmentOutPaper.Save;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentOutPaper
{
    public partial class HisTreatmentOutPaperManager : BusinessBase
    {
        public HisTreatmentOutPaperManager()
            : base()
        {

        }
        
        public HisTreatmentOutPaperManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_TREATMENT_OUT_PAPER>> Get(HisTreatmentOutPaperFilterQuery filter)
        {
            ApiResultObject<List<HIS_TREATMENT_OUT_PAPER>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_TREATMENT_OUT_PAPER> resultData = null;
                if (valid)
                {
                    resultData = new HisTreatmentOutPaperGet(param).Get(filter);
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

        /// <summary>
        /// Create or update the separate discharge paper of a treatment (api/HisTreatmentOutPaper/Save).
        /// </summary>
        [Logger]
        public ApiResultObject<HIS_TREATMENT_OUT_PAPER> Save(HisTreatmentOutPaperSDO data)
        {
            ApiResultObject<HIS_TREATMENT_OUT_PAPER> result = new ApiResultObject<HIS_TREATMENT_OUT_PAPER>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TREATMENT_OUT_PAPER resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTreatmentOutPaperSave(param).Run(data, ref resultData);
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
        public ApiResultObject<HIS_TREATMENT_OUT_PAPER> Create(HIS_TREATMENT_OUT_PAPER data)
        {
            ApiResultObject<HIS_TREATMENT_OUT_PAPER> result = new ApiResultObject<HIS_TREATMENT_OUT_PAPER>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TREATMENT_OUT_PAPER resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisTreatmentOutPaperCreate(param).Create(data);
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
        public ApiResultObject<HIS_TREATMENT_OUT_PAPER> Update(HIS_TREATMENT_OUT_PAPER data)
        {
            ApiResultObject<HIS_TREATMENT_OUT_PAPER> result = new ApiResultObject<HIS_TREATMENT_OUT_PAPER>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TREATMENT_OUT_PAPER resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisTreatmentOutPaperUpdate(param).Update(data);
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
        public ApiResultObject<HIS_TREATMENT_OUT_PAPER> ChangeLock(long id)
        {
            ApiResultObject<HIS_TREATMENT_OUT_PAPER> result = new ApiResultObject<HIS_TREATMENT_OUT_PAPER>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TREATMENT_OUT_PAPER resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTreatmentOutPaperLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_TREATMENT_OUT_PAPER> Lock(long id)
        {
            ApiResultObject<HIS_TREATMENT_OUT_PAPER> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TREATMENT_OUT_PAPER resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTreatmentOutPaperLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_TREATMENT_OUT_PAPER> Unlock(long id)
        {
            ApiResultObject<HIS_TREATMENT_OUT_PAPER> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TREATMENT_OUT_PAPER resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTreatmentOutPaperLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisTreatmentOutPaperTruncate(param).Truncate(id);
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
