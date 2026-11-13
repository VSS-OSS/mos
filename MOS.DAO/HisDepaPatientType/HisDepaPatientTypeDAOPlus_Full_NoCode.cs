using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisDepaPatientType
{
    public partial class HisDepaPatientTypeDAO : EntityBase
    {
        public List<V_HIS_DEPA_PATIENT_TYPE> GetView(HisDepaPatientTypeSO search, CommonParam param)
        {
            List<V_HIS_DEPA_PATIENT_TYPE> result = new List<V_HIS_DEPA_PATIENT_TYPE>();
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

        public V_HIS_DEPA_PATIENT_TYPE GetViewById(long id, HisDepaPatientTypeSO search)
        {
            V_HIS_DEPA_PATIENT_TYPE result = null;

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
