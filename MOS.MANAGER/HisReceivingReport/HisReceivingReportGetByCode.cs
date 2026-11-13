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
        internal HIS_RECEIVING_REPORT GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisReceivingReportFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_RECEIVING_REPORT GetByCode(string code, HisReceivingReportFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisReceivingReportDAO.GetByCode(code, filter.Query());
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
