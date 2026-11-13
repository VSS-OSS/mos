using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSereNmse
{
    public partial class HisSereNmseDAO : EntityBase
    {
        public List<V_HIS_SERE_NMSE> GetView(HisSereNmseSO search, CommonParam param)
        {
            List<V_HIS_SERE_NMSE> result = new List<V_HIS_SERE_NMSE>();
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

        public V_HIS_SERE_NMSE GetViewById(long id, HisSereNmseSO search)
        {
            V_HIS_SERE_NMSE result = null;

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
