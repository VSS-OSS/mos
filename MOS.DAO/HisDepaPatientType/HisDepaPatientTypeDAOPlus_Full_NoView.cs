using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisDepaPatientType
{
    public partial class HisDepaPatientTypeDAO : EntityBase
    {
        public HIS_DEPA_PATIENT_TYPE GetByCode(string code, HisDepaPatientTypeSO search)
        {
            HIS_DEPA_PATIENT_TYPE result = null;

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

        public Dictionary<string, HIS_DEPA_PATIENT_TYPE> GetDicByCode(HisDepaPatientTypeSO search, CommonParam param)
        {
            Dictionary<string, HIS_DEPA_PATIENT_TYPE> result = new Dictionary<string, HIS_DEPA_PATIENT_TYPE>();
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
