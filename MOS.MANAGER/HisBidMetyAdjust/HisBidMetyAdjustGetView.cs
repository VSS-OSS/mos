using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidMetyAdjust
{
    partial class HisBidMetyAdjustGet : BusinessBase
    {
        internal List<V_HIS_BID_METY_ADJUST> GetView(HisBidMetyAdjustViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBidMetyAdjustDAO.GetView(filter.Query(), param);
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
