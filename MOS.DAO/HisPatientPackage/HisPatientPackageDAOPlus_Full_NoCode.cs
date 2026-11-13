using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisPatientPackage
{
    public partial class HisPatientPackageDAO : EntityBase
    {
        public List<V_HIS_PATIENT_PACKAGE> GetView(HisPatientPackageSO search, CommonParam param)
        {
            List<V_HIS_PATIENT_PACKAGE> result = new List<V_HIS_PATIENT_PACKAGE>();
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

        public V_HIS_PATIENT_PACKAGE GetViewById(long id, HisPatientPackageSO search)
        {
            V_HIS_PATIENT_PACKAGE result = null;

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
