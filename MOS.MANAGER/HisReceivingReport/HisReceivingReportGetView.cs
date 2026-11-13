using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisReceivingReport
{
    partial class HisReceivingReportGet : BusinessBase
    {
        internal List<V_HIS_RECEIVING_REPORT> GetView(HisReceivingReportViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisReceivingReportDAO.GetView(filter.Query(), param);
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
