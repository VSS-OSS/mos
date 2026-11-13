using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisAlertReceive
{
    partial class HisAlertReceiveDelete : BusinessBase
    {
        internal HisAlertReceiveDelete()
            : base()
        {

        }

        internal HisAlertReceiveDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_ALERT_RECEIVE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisAlertReceiveCheck checker = new HisAlertReceiveCheck(param);
                valid = valid && IsNotNull(data);
                HIS_ALERT_RECEIVE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisAlertReceiveDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_ALERT_RECEIVE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisAlertReceiveCheck checker = new HisAlertReceiveCheck(param);
                List<HIS_ALERT_RECEIVE> listRaw = new List<HIS_ALERT_RECEIVE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisAlertReceiveDAO.DeleteList(listData);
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
