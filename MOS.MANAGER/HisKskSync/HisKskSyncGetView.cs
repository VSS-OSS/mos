using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskSync
{
    partial class HisKskSyncGet : BusinessBase
    {
        internal List<V_HIS_KSK_SYNC> GetView(HisKskSyncViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskSyncDAO.GetView(filter.Query(), param);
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
