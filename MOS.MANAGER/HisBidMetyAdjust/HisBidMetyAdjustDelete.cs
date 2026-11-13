using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisBidMetyAdjust
{
    partial class HisBidMetyAdjustDelete : BusinessBase
    {
        internal HisBidMetyAdjustDelete()
            : base()
        {

        }

        internal HisBidMetyAdjustDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_BID_METY_ADJUST data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBidMetyAdjustCheck checker = new HisBidMetyAdjustCheck(param);
                valid = valid && IsNotNull(data);
                HIS_BID_METY_ADJUST raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisBidMetyAdjustDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_BID_METY_ADJUST> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisBidMetyAdjustCheck checker = new HisBidMetyAdjustCheck(param);
                List<HIS_BID_METY_ADJUST> listRaw = new List<HIS_BID_METY_ADJUST>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisBidMetyAdjustDAO.DeleteList(listData);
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
