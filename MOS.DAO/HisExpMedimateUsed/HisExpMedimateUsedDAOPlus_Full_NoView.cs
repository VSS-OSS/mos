using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisExpMedimateUsed
{
    public partial class HisExpMedimateUsedDAO : EntityBase
    {
        public HIS_EXP_MEDIMATE_USED GetByCode(string code, HisExpMedimateUsedSO search)
        {
            HIS_EXP_MEDIMATE_USED result = null;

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

        public Dictionary<string, HIS_EXP_MEDIMATE_USED> GetDicByCode(HisExpMedimateUsedSO search, CommonParam param)
        {
            Dictionary<string, HIS_EXP_MEDIMATE_USED> result = new Dictionary<string, HIS_EXP_MEDIMATE_USED>();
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
