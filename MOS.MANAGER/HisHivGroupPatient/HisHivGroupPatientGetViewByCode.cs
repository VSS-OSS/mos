using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHivGroupPatient
{
    partial class HisHivGroupPatientGet : BusinessBase
    {
        internal V_HIS_HIV_GROUP_PATIENT GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisHivGroupPatientViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_HIV_GROUP_PATIENT GetViewByCode(string code, HisHivGroupPatientViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHivGroupPatientDAO.GetViewByCode(code, filter.Query());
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
