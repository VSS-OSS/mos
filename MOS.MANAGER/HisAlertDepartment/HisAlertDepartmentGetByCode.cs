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
        internal HIS_ALERT_DEPARTMENT GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisAlertDepartmentFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ALERT_DEPARTMENT GetByCode(string code, HisAlertDepartmentFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAlertDepartmentDAO.GetByCode(code, filter.Query());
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
