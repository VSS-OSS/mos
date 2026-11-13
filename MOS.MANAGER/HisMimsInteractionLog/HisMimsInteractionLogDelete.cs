using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisMimsInteractionLog
{
    partial class HisMimsInteractionLogDelete : BusinessBase
    {
        internal HisMimsInteractionLogDelete()
            : base()
        {

        }

        internal HisMimsInteractionLogDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_MIMS_INTERACTION_LOG data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisMimsInteractionLogCheck checker = new HisMimsInteractionLogCheck(param);
                valid = valid && IsNotNull(data);
                HIS_MIMS_INTERACTION_LOG raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisMimsInteractionLogDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_MIMS_INTERACTION_LOG> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisMimsInteractionLogCheck checker = new HisMimsInteractionLogCheck(param);
                List<HIS_MIMS_INTERACTION_LOG> listRaw = new List<HIS_MIMS_INTERACTION_LOG>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisMimsInteractionLogDAO.DeleteList(listData);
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
