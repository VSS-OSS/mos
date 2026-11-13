using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisAlertDepartment
{
    partial class HisAlertDepartmentDelete : BusinessBase
    {
        internal HisAlertDepartmentDelete()
            : base()
        {

        }

        internal HisAlertDepartmentDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_ALERT_DEPARTMENT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisAlertDepartmentCheck checker = new HisAlertDepartmentCheck(param);
                valid = valid && IsNotNull(data);
                HIS_ALERT_DEPARTMENT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisAlertDepartmentDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_ALERT_DEPARTMENT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisAlertDepartmentCheck checker = new HisAlertDepartmentCheck(param);
                List<HIS_ALERT_DEPARTMENT> listRaw = new List<HIS_ALERT_DEPARTMENT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisAlertDepartmentDAO.DeleteList(listData);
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
