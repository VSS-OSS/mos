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
        internal HIS_PATIENT_PACKAGE_DT GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisPatientPackageDtFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PATIENT_PACKAGE_DT GetByCode(string code, HisPatientPackageDtFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPatientPackageDtDAO.GetByCode(code, filter.Query());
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
