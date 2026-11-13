using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisKskUnderSix
{
    public partial class HisKskUnderSixDAO : EntityBase
    {
        public List<V_HIS_KSK_UNDER_SIX> GetView(HisKskUnderSixSO search, CommonParam param)
        {
            List<V_HIS_KSK_UNDER_SIX> result = new List<V_HIS_KSK_UNDER_SIX>();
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

        public V_HIS_KSK_UNDER_SIX GetViewById(long id, HisKskUnderSixSO search)
        {
            V_HIS_KSK_UNDER_SIX result = null;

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
