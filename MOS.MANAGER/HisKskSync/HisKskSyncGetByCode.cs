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
        internal HIS_KSK_SYNC GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisKskSyncFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_SYNC GetByCode(string code, HisKskSyncFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskSyncDAO.GetByCode(code, filter.Query());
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
