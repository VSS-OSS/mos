using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisPharmacology
{
    public partial class HisPharmacologyDAO : EntityBase
    {
        public List<V_HIS_PHARMACOLOGY> GetView(HisPharmacologySO search, CommonParam param)
        {
            List<V_HIS_PHARMACOLOGY> result = new List<V_HIS_PHARMACOLOGY>();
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

        public V_HIS_PHARMACOLOGY GetViewById(long id, HisPharmacologySO search)
        {
            V_HIS_PHARMACOLOGY result = null;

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
