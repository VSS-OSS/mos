using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisDiseaseDetailResult
{
    public partial class HisDiseaseDetailResultDAO : EntityBase
    {
        public List<V_HIS_DISEASE_DETAIL_RESULT> GetView(HisDiseaseDetailResultSO search, CommonParam param)
        {
            List<V_HIS_DISEASE_DETAIL_RESULT> result = new List<V_HIS_DISEASE_DETAIL_RESULT>();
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

        public V_HIS_DISEASE_DETAIL_RESULT GetViewById(long id, HisDiseaseDetailResultSO search)
        {
            V_HIS_DISEASE_DETAIL_RESULT result = null;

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
