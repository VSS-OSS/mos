using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisSereNmse
{
    public partial class HisSereNmseDAO : EntityBase
    {
        public List<V_HIS_SERE_NMSE> GetView(HisSereNmseSO search, CommonParam param)
        {
            List<V_HIS_SERE_NMSE> result = new List<V_HIS_SERE_NMSE>();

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

        public HIS_SERE_NMSE GetByCode(string code, HisSereNmseSO search)
        {
            HIS_SERE_NMSE result = null;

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
        
        public V_HIS_SERE_NMSE GetViewById(long id, HisSereNmseSO search)
        {
            V_HIS_SERE_NMSE result = null;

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

        public V_HIS_SERE_NMSE GetViewByCode(string code, HisSereNmseSO search)
        {
            V_HIS_SERE_NMSE result = null;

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

        public Dictionary<string, HIS_SERE_NMSE> GetDicByCode(HisSereNmseSO search, CommonParam param)
        {
            Dictionary<string, HIS_SERE_NMSE> result = new Dictionary<string, HIS_SERE_NMSE>();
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
