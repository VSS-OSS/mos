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
    }
}
