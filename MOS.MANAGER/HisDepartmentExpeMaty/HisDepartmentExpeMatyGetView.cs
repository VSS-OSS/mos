using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDepartmentExpeMaty
{
    partial class HisDepartmentExpeMatyGet : BusinessBase
    {
        internal List<V_HIS_DEPARTMENT_EXPE_MATY> GetView(HisDepartmentExpeMatyViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDepartmentExpeMatyDAO.GetView(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
