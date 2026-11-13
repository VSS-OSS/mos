using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisExpMedimateUsed
{
    partial class HisExpMedimateUsedGet : BusinessBase
    {
        internal List<V_HIS_EXP_MEDIMATE_USED> GetView(HisExpMedimateUsedViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisExpMedimateUsedDAO.GetView(filter.Query(), param);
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
