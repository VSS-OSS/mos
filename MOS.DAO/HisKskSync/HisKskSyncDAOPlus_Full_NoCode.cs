using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisKskSync
{
    public partial class HisKskSyncDAO : EntityBase
    {
        public List<V_HIS_KSK_SYNC> GetView(HisKskSyncSO search, CommonParam param)
        {
            List<V_HIS_KSK_SYNC> result = new List<V_HIS_KSK_SYNC>();
            try
            {
                result = GetWorker.GetView(search, param);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }
            return result;
        }

        public V_HIS_KSK_SYNC GetViewById(long id, HisKskSyncSO search)
        {
            V_HIS_KSK_SYNC result = null;

            try
            {
                result = GetWorker.GetViewById(id, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }
    }
}
