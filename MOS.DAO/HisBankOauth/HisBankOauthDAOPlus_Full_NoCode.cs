using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisBankOauth
{
    public partial class HisBankOauthDAO : EntityBase
    {
        public List<V_HIS_BANK_OAUTH> GetView(HisBankOauthSO search, CommonParam param)
        {
            List<V_HIS_BANK_OAUTH> result = new List<V_HIS_BANK_OAUTH>();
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

        public V_HIS_BANK_OAUTH GetViewById(long id, HisBankOauthSO search)
        {
            V_HIS_BANK_OAUTH result = null;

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
