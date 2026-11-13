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
        internal V_HIS_DEPARTMENT_EXPE_MATY GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisDepartmentExpeMatyViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_DEPARTMENT_EXPE_MATY GetViewByCode(string code, HisDepartmentExpeMatyViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDepartmentExpeMatyDAO.GetViewByCode(code, filter.Query());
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
