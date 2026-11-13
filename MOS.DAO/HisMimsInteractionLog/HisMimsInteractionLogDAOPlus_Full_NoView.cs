using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisMimsInteractionLog
{
    public partial class HisMimsInteractionLogDAO : EntityBase
    {
        public HIS_MIMS_INTERACTION_LOG GetByCode(string code, HisMimsInteractionLogSO search)
        {
            HIS_MIMS_INTERACTION_LOG result = null;

            try
            {
                result = GetWorker.GetByCode(code, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }

            return result;
        }

        public Dictionary<string, HIS_MIMS_INTERACTION_LOG> GetDicByCode(HisMimsInteractionLogSO search, CommonParam param)
        {
            Dictionary<string, HIS_MIMS_INTERACTION_LOG> result = new Dictionary<string, HIS_MIMS_INTERACTION_LOG>();
            try
            {
                result = GetWorker.GetDicByCode(search, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result.Clear();
            }

            return result;
        }

        public bool ExistsCode(string code, long? id)
        {

            try
            {
                return CheckWorker.ExistsCode(code, id);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                throw;
            }
        }
    }
}
