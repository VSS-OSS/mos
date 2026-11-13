using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisProcessingLock
{
    partial class HisProcessingLockGet : BusinessBase
    {
        internal V_HIS_PROCESSING_LOCK GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisProcessingLockViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_PROCESSING_LOCK GetViewByCode(string code, HisProcessingLockViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisProcessingLockDAO.GetViewByCode(code, filter.Query());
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
