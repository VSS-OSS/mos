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
        internal HisKskSyncGet()
            : base()
        {

        }

        internal HisKskSyncGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_KSK_SYNC> Get(HisKskSyncFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskSyncDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_SYNC GetById(long id)
        {
            try
            {
                return GetById(id, new HisKskSyncFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_SYNC GetById(long id, HisKskSyncFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskSyncDAO.GetById(id, filter.Query());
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
