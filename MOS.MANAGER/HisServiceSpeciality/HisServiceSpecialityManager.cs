using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceSpeciality
{
    public partial class HisServiceSpecialityManager : BusinessBase
    {
        public HisServiceSpecialityManager()
            : base()
        {

        }

        public HisServiceSpecialityManager(CommonParam param)
            : base(param)
        {

        }

		[Logger]
        public ApiResultObject<List<HIS_SERVICE_SPECIALITY>> Get(HisServiceSpecialityFilterQuery filter)
        {
            ApiResultObject<List<HIS_SERVICE_SPECIALITY>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_SERVICE_SPECIALITY> resultData = null;
                if (valid)
                {
                    resultData = new HisServiceSpecialityGet(param).Get(filter);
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
        public ApiResultObject<HIS_SERVICE_SPECIALITY> Create(HIS_SERVICE_SPECIALITY data)
        {
            ApiResultObject<HIS_SERVICE_SPECIALITY> result = new ApiResultObject<HIS_SERVICE_SPECIALITY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SERVICE_SPECIALITY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisServiceSpecialityCreate(param).Create(data);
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
        public ApiResultObject<List<HIS_SERVICE_SPECIALITY>> CreateList(List<HIS_SERVICE_SPECIALITY> data)
        {
            ApiResultObject<List<HIS_SERVICE_SPECIALITY>> result = new ApiResultObject<List<HIS_SERVICE_SPECIALITY>>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                List<HIS_SERVICE_SPECIALITY> resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisServiceSpecialityCreate(param).CreateList(data);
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
        public ApiResultObject<HIS_SERVICE_SPECIALITY> Update(HIS_SERVICE_SPECIALITY data)
        {
            ApiResultObject<HIS_SERVICE_SPECIALITY> result = new ApiResultObject<HIS_SERVICE_SPECIALITY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SERVICE_SPECIALITY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisServiceSpecialityUpdate(param).Update(data);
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
        public ApiResultObject<List<HIS_SERVICE_SPECIALITY>> UpdateList(List<HIS_SERVICE_SPECIALITY> listData)
        {
            ApiResultObject<List<HIS_SERVICE_SPECIALITY>> result = new ApiResultObject<List<HIS_SERVICE_SPECIALITY>>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNullOrEmpty(listData);
                List<HIS_SERVICE_SPECIALITY> resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisServiceSpecialityUpdate(param).UpdateList(listData);
                    resultData = isSuccess ? listData : null;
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
        public ApiResultObject<HIS_SERVICE_SPECIALITY> ChangeLock(long id)
        {
            ApiResultObject<HIS_SERVICE_SPECIALITY> result = new ApiResultObject<HIS_SERVICE_SPECIALITY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERVICE_SPECIALITY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisServiceSpecialityLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_SERVICE_SPECIALITY> Lock(long id)
        {
            ApiResultObject<HIS_SERVICE_SPECIALITY> result = null;

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERVICE_SPECIALITY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisServiceSpecialityLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_SERVICE_SPECIALITY> Unlock(long id)
        {
            ApiResultObject<HIS_SERVICE_SPECIALITY> result = null;

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SERVICE_SPECIALITY resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisServiceSpecialityLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisServiceSpecialityTruncate(param).Truncate(id);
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
        public ApiResultObject<bool> DeleteList(List<long> ids)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                bool resultData = false;
                if (valid)
                {
                    resultData = new HisServiceSpecialityTruncate(param).TruncateList(ids);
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
