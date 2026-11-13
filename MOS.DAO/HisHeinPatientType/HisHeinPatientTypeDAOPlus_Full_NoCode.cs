using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisHeinPatientType
{
    public partial class HisHeinPatientTypeDAO : EntityBase
    {
        public List<V_HIS_HEIN_PATIENT_TYPE> GetView(HisHeinPatientTypeSO search, CommonParam param)
        {
            List<V_HIS_HEIN_PATIENT_TYPE> result = new List<V_HIS_HEIN_PATIENT_TYPE>();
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

        public V_HIS_HEIN_PATIENT_TYPE GetViewById(long id, HisHeinPatientTypeSO search)
        {
            V_HIS_HEIN_PATIENT_TYPE result = null;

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
    }
}
