using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisProcessingLock
{
    partial class HisProcessingLockDelete : BusinessBase
    {
        internal HisProcessingLockDelete()
            : base()
        {

        }

        internal HisProcessingLockDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_PROCESSING_LOCK data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisProcessingLockCheck checker = new HisProcessingLockCheck(param);
                valid = valid && IsNotNull(data);
                HIS_PROCESSING_LOCK raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisProcessingLockDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_PROCESSING_LOCK> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisProcessingLockCheck checker = new HisProcessingLockCheck(param);
                List<HIS_PROCESSING_LOCK> listRaw = new List<HIS_PROCESSING_LOCK>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisProcessingLockDAO.DeleteList(listData);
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
