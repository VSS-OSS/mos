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
        internal V_HIS_KSK_SYNC GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisKskSyncViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_KSK_SYNC GetViewByCode(string code, HisKskSyncViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskSyncDAO.GetViewByCode(code, filter.Query());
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
