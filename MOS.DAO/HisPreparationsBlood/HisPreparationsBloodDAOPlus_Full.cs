using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisPreparationsBlood
{
    public partial class HisPreparationsBloodDAO : EntityBase
    {
        public List<V_HIS_PREPARATIONS_BLOOD> GetView(HisPreparationsBloodSO search, CommonParam param)
        {
            List<V_HIS_PREPARATIONS_BLOOD> result = new List<V_HIS_PREPARATIONS_BLOOD>();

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

        public HIS_PREPARATIONS_BLOOD GetByCode(string code, HisPreparationsBloodSO search)
        {
            HIS_PREPARATIONS_BLOOD result = null;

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
        
        public V_HIS_PREPARATIONS_BLOOD GetViewById(long id, HisPreparationsBloodSO search)
        {
            V_HIS_PREPARATIONS_BLOOD result = null;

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

        public V_HIS_PREPARATIONS_BLOOD GetViewByCode(string code, HisPreparationsBloodSO search)
        {
            V_HIS_PREPARATIONS_BLOOD result = null;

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

        public Dictionary<string, HIS_PREPARATIONS_BLOOD> GetDicByCode(HisPreparationsBloodSO search, CommonParam param)
        {
            Dictionary<string, HIS_PREPARATIONS_BLOOD> result = new Dictionary<string, HIS_PREPARATIONS_BLOOD>();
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
