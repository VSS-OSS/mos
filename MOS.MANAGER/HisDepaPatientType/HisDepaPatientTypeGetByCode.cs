using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDepaPatientType
{
    partial class HisDepaPatientTypeGet : BusinessBase
    {
        internal HIS_DEPA_PATIENT_TYPE GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisDepaPatientTypeFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DEPA_PATIENT_TYPE GetByCode(string code, HisDepaPatientTypeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDepaPatientTypeDAO.GetByCode(code, filter.Query());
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
