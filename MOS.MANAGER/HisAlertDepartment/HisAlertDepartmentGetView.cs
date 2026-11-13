using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAlertDepartment
{
    partial class HisAlertDepartmentGet : BusinessBase
    {
        internal List<V_HIS_ALERT_DEPARTMENT> GetView(HisAlertDepartmentViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAlertDepartmentDAO.GetView(filter.Query(), param);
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
