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
        internal HIS_PATIENT_PACKAGE GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisPatientPackageFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PATIENT_PACKAGE GetByCode(string code, HisPatientPackageFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPatientPackageDAO.GetByCode(code, filter.Query());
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
