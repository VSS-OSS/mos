using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupplyOrder
{
    partial class HisSupplyOrderDelete : BusinessBase
    {
        internal HisSupplyOrderDelete()
            : base()
        {

        }

        internal HisSupplyOrderDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_SUPPLY_ORDER data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSupplyOrderCheck checker = new HisSupplyOrderCheck(param);
                valid = valid && IsNotNull(data);
                HIS_SUPPLY_ORDER raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisSupplyOrderDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_SUPPLY_ORDER> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSupplyOrderCheck checker = new HisSupplyOrderCheck(param);
                List<HIS_SUPPLY_ORDER> listRaw = new List<HIS_SUPPLY_ORDER>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisSupplyOrderDAO.DeleteList(listData);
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
