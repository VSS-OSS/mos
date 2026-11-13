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
        internal V_HIS_ALERT_DEPARTMENT GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisAlertDepartmentViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_ALERT_DEPARTMENT GetViewByCode(string code, HisAlertDepartmentViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAlertDepartmentDAO.GetViewByCode(code, filter.Query());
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
