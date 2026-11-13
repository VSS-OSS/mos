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
        internal HIS_PROCESSING_LOCK GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisProcessingLockFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PROCESSING_LOCK GetByCode(string code, HisProcessingLockFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisProcessingLockDAO.GetByCode(code, filter.Query());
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
