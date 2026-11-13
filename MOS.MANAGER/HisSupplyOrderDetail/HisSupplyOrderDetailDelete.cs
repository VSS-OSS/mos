using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupplyOrderDetail
{
    partial class HisSupplyOrderDetailDelete : BusinessBase
    {
        internal HisSupplyOrderDetailDelete()
            : base()
        {

        }

        internal HisSupplyOrderDetailDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_SUPPLY_ORDER_DETAIL data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSupplyOrderDetailCheck checker = new HisSupplyOrderDetailCheck(param);
                valid = valid && IsNotNull(data);
                HIS_SUPPLY_ORDER_DETAIL raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisSupplyOrderDetailDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_SUPPLY_ORDER_DETAIL> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSupplyOrderDetailCheck checker = new HisSupplyOrderDetailCheck(param);
                List<HIS_SUPPLY_ORDER_DETAIL> listRaw = new List<HIS_SUPPLY_ORDER_DETAIL>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisSupplyOrderDetailDAO.DeleteList(listData);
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
