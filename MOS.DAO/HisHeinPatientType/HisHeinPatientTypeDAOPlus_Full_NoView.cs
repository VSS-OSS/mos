using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisHeinPatientType
{
    public partial class HisHeinPatientTypeDAO : EntityBase
    {
        public HIS_HEIN_PATIENT_TYPE GetByCode(string code, HisHeinPatientTypeSO search)
        {
            HIS_HEIN_PATIENT_TYPE result = null;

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

        public Dictionary<string, HIS_HEIN_PATIENT_TYPE> GetDicByCode(HisHeinPatientTypeSO search, CommonParam param)
        {
            Dictionary<string, HIS_HEIN_PATIENT_TYPE> result = new Dictionary<string, HIS_HEIN_PATIENT_TYPE>();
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
