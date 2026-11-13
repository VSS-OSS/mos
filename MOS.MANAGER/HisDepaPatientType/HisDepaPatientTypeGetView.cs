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
        internal List<V_HIS_DEPA_PATIENT_TYPE> GetView(HisDepaPatientTypeViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDepaPatientTypeDAO.GetView(filter.Query(), param);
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
