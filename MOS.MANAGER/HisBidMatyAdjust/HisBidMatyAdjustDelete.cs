using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisBidMatyAdjust
{
    partial class HisBidMatyAdjustDelete : BusinessBase
    {
        internal HisBidMatyAdjustDelete()
            : base()
        {

        }

        internal HisBidMatyAdjustDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_BID_MATY_ADJUST data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBidMatyAdjustCheck checker = new HisBidMatyAdjustCheck(param);
                valid = valid && IsNotNull(data);
                HIS_BID_MATY_ADJUST raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisBidMatyAdjustDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_BID_MATY_ADJUST> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisBidMatyAdjustCheck checker = new HisBidMatyAdjustCheck(param);
                List<HIS_BID_MATY_ADJUST> listRaw = new List<HIS_BID_MATY_ADJUST>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisBidMatyAdjustDAO.DeleteList(listData);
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
