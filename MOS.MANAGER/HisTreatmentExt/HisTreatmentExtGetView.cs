using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentExt
{
    partial class HisTreatmentExtGet : BusinessBase
    {
        internal List<V_HIS_TREATMENT_EXT> GetView(HisTreatmentExtViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentExtDAO.GetView(filter.Query(), param);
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
