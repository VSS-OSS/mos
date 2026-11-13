using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupportRequest
{
    partial class HisSupportRequestDelete : BusinessBase
    {
        internal HisSupportRequestDelete()
            : base()
        {

        }

        internal HisSupportRequestDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_SUPPORT_REQUEST data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSupportRequestCheck checker = new HisSupportRequestCheck(param);
                valid = valid && IsNotNull(data);
                HIS_SUPPORT_REQUEST raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisSupportRequestDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_SUPPORT_REQUEST> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSupportRequestCheck checker = new HisSupportRequestCheck(param);
                List<HIS_SUPPORT_REQUEST> listRaw = new List<HIS_SUPPORT_REQUEST>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisSupportRequestDAO.DeleteList(listData);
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
