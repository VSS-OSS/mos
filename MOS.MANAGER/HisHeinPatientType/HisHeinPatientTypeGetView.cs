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
        internal List<V_HIS_HEIN_PATIENT_TYPE> GetView(HisHeinPatientTypeViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHeinPatientTypeDAO.GetView(filter.Query(), param);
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
