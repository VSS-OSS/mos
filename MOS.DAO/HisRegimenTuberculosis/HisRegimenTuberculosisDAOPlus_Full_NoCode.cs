using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisRegimenTuberculosis
{
    public partial class HisRegimenTuberculosisDAO : EntityBase
    {
        public List<V_HIS_REGIMEN_TUBERCULOSIS> GetView(HisRegimenTuberculosisSO search, CommonParam param)
        {
            List<V_HIS_REGIMEN_TUBERCULOSIS> result = new List<V_HIS_REGIMEN_TUBERCULOSIS>();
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

        public V_HIS_REGIMEN_TUBERCULOSIS GetViewById(long id, HisRegimenTuberculosisSO search)
        {
            V_HIS_REGIMEN_TUBERCULOSIS result = null;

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
