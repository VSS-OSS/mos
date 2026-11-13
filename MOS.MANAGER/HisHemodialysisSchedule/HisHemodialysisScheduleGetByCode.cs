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
        internal HIS_HEMODIALYSIS_SCHEDULE GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisHemodialysisScheduleFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_HEMODIALYSIS_SCHEDULE GetByCode(string code, HisHemodialysisScheduleFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHemodialysisScheduleDAO.GetByCode(code, filter.Query());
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
