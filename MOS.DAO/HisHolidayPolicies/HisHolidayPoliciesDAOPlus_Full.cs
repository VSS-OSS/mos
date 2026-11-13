using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisHolidayPolicies
{
    public partial class HisHolidayPoliciesDAO : EntityBase
    {
        public List<V_HIS_HOLIDAY_POLICIES> GetView(HisHolidayPoliciesSO search, CommonParam param)
        {
            List<V_HIS_HOLIDAY_POLICIES> result = new List<V_HIS_HOLIDAY_POLICIES>();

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

        public HIS_HOLIDAY_POLICIES GetByCode(string code, HisHolidayPoliciesSO search)
        {
            HIS_HOLIDAY_POLICIES result = null;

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
        
        public V_HIS_HOLIDAY_POLICIES GetViewById(long id, HisHolidayPoliciesSO search)
        {
            V_HIS_HOLIDAY_POLICIES result = null;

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

        public V_HIS_HOLIDAY_POLICIES GetViewByCode(string code, HisHolidayPoliciesSO search)
        {
            V_HIS_HOLIDAY_POLICIES result = null;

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

        public Dictionary<string, HIS_HOLIDAY_POLICIES> GetDicByCode(HisHolidayPoliciesSO search, CommonParam param)
        {
            Dictionary<string, HIS_HOLIDAY_POLICIES> result = new Dictionary<string, HIS_HOLIDAY_POLICIES>();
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
