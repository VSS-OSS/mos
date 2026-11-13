using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisGfrAlertLog
{
    partial class HisGfrAlertLogDelete : BusinessBase
    {
        internal HisGfrAlertLogDelete()
            : base()
        {

        }

        internal HisGfrAlertLogDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_GFR_ALERT_LOG data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisGfrAlertLogCheck checker = new HisGfrAlertLogCheck(param);
                valid = valid && IsNotNull(data);
                HIS_GFR_ALERT_LOG raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisGfrAlertLogDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_GFR_ALERT_LOG> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisGfrAlertLogCheck checker = new HisGfrAlertLogCheck(param);
                List<HIS_GFR_ALERT_LOG> listRaw = new List<HIS_GFR_ALERT_LOG>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisGfrAlertLogDAO.DeleteList(listData);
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
