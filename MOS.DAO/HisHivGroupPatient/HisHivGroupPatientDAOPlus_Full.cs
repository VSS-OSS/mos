using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisHivGroupPatient
{
    public partial class HisHivGroupPatientDAO : EntityBase
    {
        public List<V_HIS_HIV_GROUP_PATIENT> GetView(HisHivGroupPatientSO search, CommonParam param)
        {
            List<V_HIS_HIV_GROUP_PATIENT> result = new List<V_HIS_HIV_GROUP_PATIENT>();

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

        public HIS_HIV_GROUP_PATIENT GetByCode(string code, HisHivGroupPatientSO search)
        {
            HIS_HIV_GROUP_PATIENT result = null;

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
        
        public V_HIS_HIV_GROUP_PATIENT GetViewById(long id, HisHivGroupPatientSO search)
        {
            V_HIS_HIV_GROUP_PATIENT result = null;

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

        public V_HIS_HIV_GROUP_PATIENT GetViewByCode(string code, HisHivGroupPatientSO search)
        {
            V_HIS_HIV_GROUP_PATIENT result = null;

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

        public Dictionary<string, HIS_HIV_GROUP_PATIENT> GetDicByCode(HisHivGroupPatientSO search, CommonParam param)
        {
            Dictionary<string, HIS_HIV_GROUP_PATIENT> result = new Dictionary<string, HIS_HIV_GROUP_PATIENT>();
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
