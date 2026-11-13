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

        public HIS_KSK_PROFILE GetByCode(string code, HisKskProfileSO search)
        {
            HIS_KSK_PROFILE result = null;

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

        public V_HIS_KSK_PROFILE GetViewByCode(string code, HisKskProfileSO search)
        {
            V_HIS_KSK_PROFILE result = null;

            try
            {
                result = GetWorker.GetViewByCode(code, search);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        public Dictionary<string, HIS_KSK_PROFILE> GetDicByCode(HisKskProfileSO search, CommonParam param)
        {
            Dictionary<string, HIS_KSK_PROFILE> result = new Dictionary<string, HIS_KSK_PROFILE>();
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
