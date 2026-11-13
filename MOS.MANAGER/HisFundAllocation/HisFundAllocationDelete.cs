using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisFundAllocation
{
    partial class HisFundAllocationDelete : BusinessBase
    {
        internal HisFundAllocationDelete()
            : base()
        {

        }

        internal HisFundAllocationDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_FUND_ALLOCATION data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisFundAllocationCheck checker = new HisFundAllocationCheck(param);
                valid = valid && IsNotNull(data);
                HIS_FUND_ALLOCATION raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisFundAllocationDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_FUND_ALLOCATION> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisFundAllocationCheck checker = new HisFundAllocationCheck(param);
                List<HIS_FUND_ALLOCATION> listRaw = new List<HIS_FUND_ALLOCATION>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisFundAllocationDAO.DeleteList(listData);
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
