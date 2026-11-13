using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisBltyPreparations
{
    public partial class HisBltyPreparationsDAO : EntityBase
    {
        public List<V_HIS_BLTY_PREPARATIONS> GetView(HisBltyPreparationsSO search, CommonParam param)
        {
            List<V_HIS_BLTY_PREPARATIONS> result = new List<V_HIS_BLTY_PREPARATIONS>();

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

        public HIS_BLTY_PREPARATIONS GetByCode(string code, HisBltyPreparationsSO search)
        {
            HIS_BLTY_PREPARATIONS result = null;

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
        
        public V_HIS_BLTY_PREPARATIONS GetViewById(long id, HisBltyPreparationsSO search)
        {
            V_HIS_BLTY_PREPARATIONS result = null;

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

        public V_HIS_BLTY_PREPARATIONS GetViewByCode(string code, HisBltyPreparationsSO search)
        {
            V_HIS_BLTY_PREPARATIONS result = null;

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

        public Dictionary<string, HIS_BLTY_PREPARATIONS> GetDicByCode(HisBltyPreparationsSO search, CommonParam param)
        {
            Dictionary<string, HIS_BLTY_PREPARATIONS> result = new Dictionary<string, HIS_BLTY_PREPARATIONS>();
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
