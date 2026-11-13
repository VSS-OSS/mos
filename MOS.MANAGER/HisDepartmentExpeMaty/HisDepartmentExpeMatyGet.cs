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
        internal HisDepartmentExpeMatyGet()
            : base()
        {

        }

        internal HisDepartmentExpeMatyGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_DEPARTMENT_EXPE_MATY> Get(HisDepartmentExpeMatyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDepartmentExpeMatyDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DEPARTMENT_EXPE_MATY GetById(long id)
        {
            try
            {
                return GetById(id, new HisDepartmentExpeMatyFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DEPARTMENT_EXPE_MATY GetById(long id, HisDepartmentExpeMatyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDepartmentExpeMatyDAO.GetById(id, filter.Query());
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
