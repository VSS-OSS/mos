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
        internal V_HIS_DEPA_PATIENT_TYPE GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisDepaPatientTypeViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_DEPA_PATIENT_TYPE GetViewByCode(string code, HisDepaPatientTypeViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDepaPatientTypeDAO.GetViewByCode(code, filter.Query());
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
