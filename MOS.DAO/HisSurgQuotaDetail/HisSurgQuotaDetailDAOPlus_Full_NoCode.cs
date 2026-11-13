using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSurgQuotaDetail
{
    public partial class HisSurgQuotaDetailDAO : EntityBase
    {
        public List<V_HIS_SURG_QUOTA_DETAIL> GetView(HisSurgQuotaDetailSO search, CommonParam param)
        {
            List<V_HIS_SURG_QUOTA_DETAIL> result = new List<V_HIS_SURG_QUOTA_DETAIL>();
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

        public V_HIS_SURG_QUOTA_DETAIL GetViewById(long id, HisSurgQuotaDetailSO search)
        {
            V_HIS_SURG_QUOTA_DETAIL result = null;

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
