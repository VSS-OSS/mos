using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using MOS.SDO;
using MOS.MANAGER.HisAppointment.Register;
using MOS.MANAGER.HisAppointment.Process;
using MOS.MANAGER.HisAppointment.Cancel;
using MOS.MANAGER.HisAppointment.Undo;
using MOS.MANAGER.HisAppointment.Approve;

namespace MOS.MANAGER.HisAppointment
{
    public partial class HisAppointmentManager : BusinessBase
    {
        public HisAppointmentManager()
            : base()
        {

        }

        public HisAppointmentManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<List<HIS_APPOINTMENT>> Get(HisAppointmentFilterQuery filter)
        {
            ApiResultObject<List<HIS_APPOINTMENT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_APPOINTMENT> resultData = null;
                if (valid)
                {
                    resultData = new HisAppointmentGet(param).Get(filter);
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
        public ApiResultObject<HIS_APPOINTMENT> Create(HIS_APPOINTMENT data)
        {
            ApiResultObject<HIS_APPOINTMENT> result = new ApiResultObject<HIS_APPOINTMENT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_APPOINTMENT resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAppointmentCreate(param).Create(data);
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
        public ApiResultObject<HisAppointmentRegisterResultSDO> Register(HisAppointmentRegisterSDO data)
        {
            ApiResultObject<HisAppointmentRegisterResultSDO> result = new ApiResultObject<HisAppointmentRegisterResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HisAppointmentRegisterResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAppointmentRegister(param).Run(data, ref resultData);
                    resultData = isSuccess ? resultData : null;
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
        public ApiResultObject<HIS_APPOINTMENT> Update(HIS_APPOINTMENT data)
        {
            ApiResultObject<HIS_APPOINTMENT> result = new ApiResultObject<HIS_APPOINTMENT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_APPOINTMENT resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAppointmentUpdate(param).Update(data);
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
        public ApiResultObject<HIS_APPOINTMENT> ChangeLock(long id)
        {
            ApiResultObject<HIS_APPOINTMENT> result = new ApiResultObject<HIS_APPOINTMENT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_APPOINTMENT resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAppointmentLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_APPOINTMENT> Lock(long id)
        {
            ApiResultObject<HIS_APPOINTMENT> result = null;

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_APPOINTMENT resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAppointmentLock(param).Lock(id, ref resultData);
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
        public ApiResultObject<HIS_APPOINTMENT> Unlock(long id)
        {
            ApiResultObject<HIS_APPOINTMENT> result = null;

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_APPOINTMENT resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAppointmentLock(param).Unlock(id, ref resultData);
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
                    resultData = new HisAppointmentTruncate(param).Truncate(id);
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
        public ApiResultObject<HIS_APPOINTMENT> Process(long id)
        {
            ApiResultObject<HIS_APPOINTMENT> result = new ApiResultObject<HIS_APPOINTMENT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_APPOINTMENT resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAppointmentProcess(param).Run(id, ref resultData);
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
        public ApiResultObject<HIS_APPOINTMENT> Cancel(AppointmentCancelSDO data)
        {
            ApiResultObject<HIS_APPOINTMENT> result = new ApiResultObject<HIS_APPOINTMENT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_APPOINTMENT resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAppointmentCancel(param).Run(data, ref resultData);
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

        /// <summary>Duyet kham lich hen: tiep don dung phong, dung STT da dat (vCong 62017)</summary>
        [Logger]
        public ApiResultObject<HIS_APPOINTMENT> Approve(HisAppointmentApproveSDO data)
        {
            ApiResultObject<HIS_APPOINTMENT> result = new ApiResultObject<HIS_APPOINTMENT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_APPOINTMENT resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAppointmentApprove(param).Run(data, ref resultData);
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
        public ApiResultObject<HIS_APPOINTMENT> Undo(long id)
        {
            ApiResultObject<HIS_APPOINTMENT> result = new ApiResultObject<HIS_APPOINTMENT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_APPOINTMENT resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisAppointmentUndo(param).Run(id, ref resultData);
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
