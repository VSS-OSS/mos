using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHemodialysisSchedule
{
    partial class HisHemodialysisScheduleGet : BusinessBase
    {
        internal List<V_HIS_HEMODIALYSIS_SCHEDULE> GetView(HisHemodialysisScheduleViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHemodialysisScheduleDAO.GetView(filter.Query(), param);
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
