using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisRegimenTemp
{
    public partial class HisRegimenTempDAO : EntityBase
    {
        public List<V_HIS_REGIMEN_TEMP> GetView(HisRegimenTempSO search, CommonParam param)
        {
            List<V_HIS_REGIMEN_TEMP> result = new List<V_HIS_REGIMEN_TEMP>();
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

        public V_HIS_REGIMEN_TEMP GetViewById(long id, HisRegimenTempSO search)
        {
            V_HIS_REGIMEN_TEMP result = null;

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
