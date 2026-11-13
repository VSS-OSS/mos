using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;

namespace MOS.MANAGER.HisPatientPackage
{
    partial class HisPatientPackageLock : BusinessBase
    {
        internal HisPatientPackageLock()
            : base()
        {

        }

        internal HisPatientPackageLock(CommonParam paramLock)
            : base(paramLock)
        {

        }
		
		internal bool Lock(long id, ref HIS_PATIENT_PACKAGE resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = valid && IsGreaterThanZero(id);
                if (valid)
                {
                    HIS_PATIENT_PACKAGE data = new HisPatientPackageGet().GetById(id);
                    if (data != null)
                    {
                        data.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__FALSE;
                        result = DAOWorker.HisPatientPackageDAO.Update(data);
                        resultData = result ? data : null;
                    }
                    else
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
		
		internal bool Unlock(long id, ref HIS_PATIENT_PACKAGE resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = valid && IsGreaterThanZero(id);
                if (valid)
                {
                    HIS_PATIENT_PACKAGE data = new HisPatientPackageGet().GetById(id);
                    if (data != null)
                    {
                        data.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                        result = DAOWorker.HisPatientPackageDAO.Update(data);
                        resultData = result ? data : null;
                    }
                    else
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool ChangeLock(HIS_PATIENT_PACKAGE data, ref HIS_PATIENT_PACKAGE resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_PATIENT_PACKAGE raw = null;
                valid = valid && IsNotNull(data);
                valid = valid && new HisPatientPackageCheck().VerifyId(data.ID, ref raw);
                if (valid && raw != null)
                {
                    raw.IS_ACTIVE = data.IS_ACTIVE;
                    raw.LOCKED_REASON = data.LOCKED_REASON;
                    result = DAOWorker.HisPatientPackageDAO.Update(raw);
                    if (result) resultData = raw;


                }
                else
                {
                    BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
