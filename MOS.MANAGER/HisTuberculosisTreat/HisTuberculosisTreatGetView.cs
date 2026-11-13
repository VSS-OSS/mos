using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTuberculosisTreat
{
    partial class HisTuberculosisTreatGet : BusinessBase
    {
        internal List<V_HIS_TUBERCULOSIS_TREAT> GetView(HisTuberculosisTreatViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTuberculosisTreatDAO.GetView(filter.Query(), param);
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
