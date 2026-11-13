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
        internal List<V_HIS_PROCESSING_LOCK> GetView(HisProcessingLockViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisProcessingLockDAO.GetView(filter.Query(), param);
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
