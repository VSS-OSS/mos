using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisDepartmentExpeMaty
{
    partial class HisDepartmentExpeMatyDelete : BusinessBase
    {
        internal HisDepartmentExpeMatyDelete()
            : base()
        {

        }

        internal HisDepartmentExpeMatyDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_DEPARTMENT_EXPE_MATY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDepartmentExpeMatyCheck checker = new HisDepartmentExpeMatyCheck(param);
                valid = valid && IsNotNull(data);
                HIS_DEPARTMENT_EXPE_MATY raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisDepartmentExpeMatyDAO.Delete(data);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool DeleteList(List<HIS_DEPARTMENT_EXPE_MATY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisDepartmentExpeMatyCheck checker = new HisDepartmentExpeMatyCheck(param);
                List<HIS_DEPARTMENT_EXPE_MATY> listRaw = new List<HIS_DEPARTMENT_EXPE_MATY>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisDepartmentExpeMatyDAO.DeleteList(listData);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
