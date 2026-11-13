using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisPatientPackageDt
{
    public partial class HisPatientPackageDtDAO : EntityBase
    {
        public List<V_HIS_PATIENT_PACKAGE_DT> GetView(HisPatientPackageDtSO search, CommonParam param)
        {
            List<V_HIS_PATIENT_PACKAGE_DT> result = new List<V_HIS_PATIENT_PACKAGE_DT>();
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

        public V_HIS_PATIENT_PACKAGE_DT GetViewById(long id, HisPatientPackageDtSO search)
        {
            V_HIS_PATIENT_PACKAGE_DT result = null;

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
