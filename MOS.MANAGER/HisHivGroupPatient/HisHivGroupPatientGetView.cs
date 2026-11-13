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
        internal List<V_HIS_HIV_GROUP_PATIENT> GetView(HisHivGroupPatientViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHivGroupPatientDAO.GetView(filter.Query(), param);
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
