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
        internal V_HIS_HEMODIALYSIS_SCHEDULE GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisHemodialysisScheduleViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_HEMODIALYSIS_SCHEDULE GetViewByCode(string code, HisHemodialysisScheduleViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHemodialysisScheduleDAO.GetViewByCode(code, filter.Query());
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
