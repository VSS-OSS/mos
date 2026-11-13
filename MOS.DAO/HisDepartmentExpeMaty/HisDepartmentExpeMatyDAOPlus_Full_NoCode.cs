using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Collections.Generic;

namespace MOS.DAO.HisDepartmentExpeMaty
{
    public partial class HisDepartmentExpeMatyDAO : EntityBase
    {
        public List<V_HIS_DEPARTMENT_EXPE_MATY> GetView(HisDepartmentExpeMatySO search, CommonParam param)
        {
            List<V_HIS_DEPARTMENT_EXPE_MATY> result = new List<V_HIS_DEPARTMENT_EXPE_MATY>();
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

        public V_HIS_DEPARTMENT_EXPE_MATY GetViewById(long id, HisDepartmentExpeMatySO search)
        {
            V_HIS_DEPARTMENT_EXPE_MATY result = null;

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
