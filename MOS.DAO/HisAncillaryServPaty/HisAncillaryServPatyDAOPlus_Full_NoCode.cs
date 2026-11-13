using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisAncillaryServPaty
{
    public partial class HisAncillaryServPatyDAO : EntityBase
    {
        public List<V_HIS_ANCILLARY_SERV_PATY> GetView(HisAncillaryServPatySO search, CommonParam param)
        {
            List<V_HIS_ANCILLARY_SERV_PATY> result = new List<V_HIS_ANCILLARY_SERV_PATY>();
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

        public V_HIS_ANCILLARY_SERV_PATY GetViewById(long id, HisAncillaryServPatySO search)
        {
            V_HIS_ANCILLARY_SERV_PATY result = null;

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
