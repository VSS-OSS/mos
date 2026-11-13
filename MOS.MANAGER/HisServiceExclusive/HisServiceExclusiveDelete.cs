using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceExclusive
{
    partial class HisServiceExclusiveDelete : BusinessBase
    {
        internal HisServiceExclusiveDelete()
            : base()
        {

        }

        internal HisServiceExclusiveDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_SERVICE_EXCLUSIVE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisServiceExclusiveCheck checker = new HisServiceExclusiveCheck(param);
                valid = valid && IsNotNull(data);
                HIS_SERVICE_EXCLUSIVE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisServiceExclusiveDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_SERVICE_EXCLUSIVE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisServiceExclusiveCheck checker = new HisServiceExclusiveCheck(param);
                List<HIS_SERVICE_EXCLUSIVE> listRaw = new List<HIS_SERVICE_EXCLUSIVE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisServiceExclusiveDAO.DeleteList(listData);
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
