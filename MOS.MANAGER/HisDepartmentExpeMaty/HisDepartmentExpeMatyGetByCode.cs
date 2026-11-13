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
        internal HIS_DEPARTMENT_EXPE_MATY GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisDepartmentExpeMatyFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DEPARTMENT_EXPE_MATY GetByCode(string code, HisDepartmentExpeMatyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDepartmentExpeMatyDAO.GetByCode(code, filter.Query());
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
