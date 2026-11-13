using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisKskUnderSix
{
    public partial class HisKskUnderSixDAO : EntityBase
    {
        public HIS_KSK_UNDER_SIX GetByCode(string code, HisKskUnderSixSO search)
        {
            HIS_KSK_UNDER_SIX result = null;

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

        public Dictionary<string, HIS_KSK_UNDER_SIX> GetDicByCode(HisKskUnderSixSO search, CommonParam param)
        {
            Dictionary<string, HIS_KSK_UNDER_SIX> result = new Dictionary<string, HIS_KSK_UNDER_SIX>();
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
