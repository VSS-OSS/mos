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
        internal HisAlertDepartmentGet()
            : base()
        {

        }

        internal HisAlertDepartmentGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_ALERT_DEPARTMENT> Get(HisAlertDepartmentFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAlertDepartmentDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ALERT_DEPARTMENT GetById(long id)
        {
            try
            {
                return GetById(id, new HisAlertDepartmentFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ALERT_DEPARTMENT GetById(long id, HisAlertDepartmentFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAlertDepartmentDAO.GetById(id, filter.Query());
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
