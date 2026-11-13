using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSurgQuota
{
    public partial class HisSurgQuotaDAO : EntityBase
    {
        public List<V_HIS_SURG_QUOTA> GetView(HisSurgQuotaSO search, CommonParam param)
        {
            List<V_HIS_SURG_QUOTA> result = new List<V_HIS_SURG_QUOTA>();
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

        public V_HIS_SURG_QUOTA GetViewById(long id, HisSurgQuotaSO search)
        {
            V_HIS_SURG_QUOTA result = null;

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
