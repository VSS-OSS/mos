using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisPatientPackage.CreateSdo;
using MOS.MANAGER.HisPatientPackage.UpdateSdo;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientPackage
{
    public partial class HisPatientPackageManager : BusinessBase
    {
        public HisPatientPackageManager()
            : base()
        {

        }
        
        public HisPatientPackageManager(CommonParam param)
            : base(param)
        {

        }

        /// <summary>
        /// Luu lich su tac dong (event log) cho goi dich vu benh nhan
        /// </summary>
        private void WriteEventLog(MOS.LibraryEventLog.EventLog.Enum en, HIS_PATIENT_PACKAGE data)
        {
            try
            {
                if (data == null) return;
                string detail = String.Format("ID: {0}. Gói: {1}. Mã BN(PATIENT_ID): {2}", data.ID, data.PACKAGE_NAME, data.PATIENT_ID);
                new EventLogGenerator(en, detail).Run();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

		[Logger]
        public ApiResultObject<List<HIS_PATIENT_PACKAGE>> Get(HisPatientPackageFilterQuery filter)
        {
            ApiResultObject<List<HIS_PATIENT_PACKAGE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_PATIENT_PACKAGE> resultData = null;
                if (valid)
                {
                    resultData = new HisPatientPackageGet(param).Get(filter);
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
        public ApiResultObject<HIS_PATIENT_PACKAGE> Create(HIS_PATIENT_PACKAGE data)
        {
            ApiResultObject<HIS_PATIENT_PACKAGE> result = new ApiResultObject<HIS_PATIENT_PACKAGE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_PATIENT_PACKAGE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisPatientPackageCreate(param).Create(data);
                    resultData = isSuccess ? data : null;
                    if (isSuccess) this.WriteEventLog(MOS.LibraryEventLog.EventLog.Enum.HisPatientPackage_Tao, resultData);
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
        public ApiResultObject<HIS_PATIENT_PACKAGE> Update(HIS_PATIENT_PACKAGE data)
        {
            ApiResultObject<HIS_PATIENT_PACKAGE> result = new ApiResultObject<HIS_PATIENT_PACKAGE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_PATIENT_PACKAGE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
					isSuccess = new HisPatientPackageUpdate(param).Update(data);
                    resultData = isSuccess ? data : null;
                    if (isSuccess) this.WriteEventLog(MOS.LibraryEventLog.EventLog.Enum.HisPatientPackage_Sua, resultData);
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
        public ApiResultObject<PatientPackageResultSDO> CreateSdo(PatientPackageCreateSDO data)
        {
            ApiResultObject<PatientPackageResultSDO> result = new ApiResultObject<PatientPackageResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                PatientPackageResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPatientPackageCreateSdo(param).Run(data, ref resultData);
                    if (isSuccess && resultData != null) this.WriteEventLog(MOS.LibraryEventLog.EventLog.Enum.HisPatientPackage_Tao, resultData.PatientPackage);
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
        public ApiResultObject<PatientPackageResultSDO> UpdateSdo(PatientPackageUpdateSDO data)
        {
            ApiResultObject<PatientPackageResultSDO> result = new ApiResultObject<PatientPackageResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                PatientPackageResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPatientPackageUpdateSdo(param).Run(data, ref resultData);
                    if (isSuccess && resultData != null) this.WriteEventLog(MOS.LibraryEventLog.EventLog.Enum.HisPatientPackage_Sua, resultData.PatientPackage);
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
        public ApiResultObject<HIS_PATIENT_PACKAGE> ChangeLock(HIS_PATIENT_PACKAGE data)
        {
            ApiResultObject<HIS_PATIENT_PACKAGE> result = new ApiResultObject<HIS_PATIENT_PACKAGE>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PATIENT_PACKAGE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPatientPackageLock(param).ChangeLock(data, ref resultData);
                    if (isSuccess && resultData != null)
                    {
                        MOS.LibraryEventLog.EventLog.Enum en = resultData.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE
                            ? MOS.LibraryEventLog.EventLog.Enum.HisPatientPackage_MoKhoa
                            : MOS.LibraryEventLog.EventLog.Enum.HisPatientPackage_Khoa;
                        this.WriteEventLog(en, resultData);
                    }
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
        public ApiResultObject<HIS_PATIENT_PACKAGE> Lock(long id)
        {
            ApiResultObject<HIS_PATIENT_PACKAGE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PATIENT_PACKAGE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPatientPackageLock(param).Lock(id, ref resultData);
                    if (isSuccess) this.WriteEventLog(MOS.LibraryEventLog.EventLog.Enum.HisPatientPackage_Khoa, resultData);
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
        public ApiResultObject<HIS_PATIENT_PACKAGE> Unlock(long id)
        {
            ApiResultObject<HIS_PATIENT_PACKAGE> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_PATIENT_PACKAGE resultData = null;
				bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisPatientPackageLock(param).Unlock(id, ref resultData);
                    if (isSuccess) this.WriteEventLog(MOS.LibraryEventLog.EventLog.Enum.HisPatientPackage_MoKhoa, resultData);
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
                    HIS_PATIENT_PACKAGE existed = new HisPatientPackageGet(param).GetById(id);
                    resultData = new HisPatientPackageTruncate(param).Truncate(id);
                    if (resultData) this.WriteEventLog(MOS.LibraryEventLog.EventLog.Enum.HisPatientPackage_Xoa, existed);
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
