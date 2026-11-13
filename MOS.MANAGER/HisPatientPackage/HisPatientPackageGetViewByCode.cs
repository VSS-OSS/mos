using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientPackage
{
    partial class HisPatientPackageGet : BusinessBase
    {
        internal V_HIS_PATIENT_PACKAGE GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisPatientPackageViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_PATIENT_PACKAGE GetViewByCode(string code, HisPatientPackageViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPatientPackageDAO.GetViewByCode(code, filter.Query());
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
