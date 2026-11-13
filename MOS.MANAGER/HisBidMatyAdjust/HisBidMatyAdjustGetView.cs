using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidMatyAdjust
{
    partial class HisBidMatyAdjustGet : BusinessBase
    {
        internal List<V_HIS_BID_MATY_ADJUST> GetView(HisBidMatyAdjustViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBidMatyAdjustDAO.GetView(filter.Query(), param);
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
