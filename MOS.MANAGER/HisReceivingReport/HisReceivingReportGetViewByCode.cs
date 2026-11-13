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
        internal V_HIS_RECEIVING_REPORT GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisReceivingReportViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_RECEIVING_REPORT GetViewByCode(string code, HisReceivingReportViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisReceivingReportDAO.GetViewByCode(code, filter.Query());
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
