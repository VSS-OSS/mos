using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupportRequestFile
{
    partial class HisSupportRequestFileDelete : BusinessBase
    {
        internal HisSupportRequestFileDelete()
            : base()
        {

        }

        internal HisSupportRequestFileDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_SUPPORT_REQUEST_FILE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSupportRequestFileCheck checker = new HisSupportRequestFileCheck(param);
                valid = valid && IsNotNull(data);
                HIS_SUPPORT_REQUEST_FILE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisSupportRequestFileDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_SUPPORT_REQUEST_FILE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSupportRequestFileCheck checker = new HisSupportRequestFileCheck(param);
                List<HIS_SUPPORT_REQUEST_FILE> listRaw = new List<HIS_SUPPORT_REQUEST_FILE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisSupportRequestFileDAO.DeleteList(listData);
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
