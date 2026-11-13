using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisInteractionReason
{
    partial class HisInteractionReasonDelete : BusinessBase
    {
        internal HisInteractionReasonDelete()
            : base()
        {

        }

        internal HisInteractionReasonDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_INTERACTION_REASON data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisInteractionReasonCheck checker = new HisInteractionReasonCheck(param);
                valid = valid && IsNotNull(data);
                HIS_INTERACTION_REASON raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisInteractionReasonDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_INTERACTION_REASON> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisInteractionReasonCheck checker = new HisInteractionReasonCheck(param);
                List<HIS_INTERACTION_REASON> listRaw = new List<HIS_INTERACTION_REASON>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisInteractionReasonDAO.DeleteList(listData);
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
