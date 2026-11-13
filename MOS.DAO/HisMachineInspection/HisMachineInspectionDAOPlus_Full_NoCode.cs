using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisMachineInspection
{
    public partial class HisMachineInspectionDAO : EntityBase
    {
        public List<V_HIS_MACHINE_INSPECTION> GetView(HisMachineInspectionSO search, CommonParam param)
        {
            List<V_HIS_MACHINE_INSPECTION> result = new List<V_HIS_MACHINE_INSPECTION>();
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

        public V_HIS_MACHINE_INSPECTION GetViewById(long id, HisMachineInspectionSO search)
        {
            V_HIS_MACHINE_INSPECTION result = null;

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
