using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisKskProfile
{
    public partial class HisKskProfileDAO : EntityBase
    {
        public List<V_HIS_KSK_PROFILE> GetView(HisKskProfileSO search, CommonParam param)
        {
            List<V_HIS_KSK_PROFILE> result = new List<V_HIS_KSK_PROFILE>();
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

        public V_HIS_KSK_PROFILE GetViewById(long id, HisKskProfileSO search)
        {
            V_HIS_KSK_PROFILE result = null;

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
