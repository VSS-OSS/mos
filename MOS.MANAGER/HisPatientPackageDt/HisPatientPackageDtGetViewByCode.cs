using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientPackageDt
{
    partial class HisPatientPackageDtGet : BusinessBase
    {
        internal V_HIS_PATIENT_PACKAGE_DT GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisPatientPackageDtViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_PATIENT_PACKAGE_DT GetViewByCode(string code, HisPatientPackageDtViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPatientPackageDtDAO.GetViewByCode(code, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
