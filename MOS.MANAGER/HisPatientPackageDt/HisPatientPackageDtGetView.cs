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
        internal List<V_HIS_PATIENT_PACKAGE_DT> GetView(HisPatientPackageDtViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPatientPackageDtDAO.GetView(filter.Query(), param);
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
