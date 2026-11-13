using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHeinPatientType
{
    partial class HisHeinPatientTypeGet : BusinessBase
    {
        internal V_HIS_HEIN_PATIENT_TYPE GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisHeinPatientTypeViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_HEIN_PATIENT_TYPE GetViewByCode(string code, HisHeinPatientTypeViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHeinPatientTypeDAO.GetViewByCode(code, filter.Query());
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
