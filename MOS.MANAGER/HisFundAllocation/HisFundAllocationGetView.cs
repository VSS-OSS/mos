using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisFundAllocation
{
    partial class HisFundAllocationGet : BusinessBase
    {
        internal List<V_HIS_FUND_ALLOCATION> GetView(HisFundAllocationViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisFundAllocationDAO.GetView(filter.Query(), param);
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
