using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransactionDiscount
{
    partial class HisTransactionDiscountDelete : BusinessBase
    {
        internal HisTransactionDiscountDelete()
            : base()
        {

        }

        internal HisTransactionDiscountDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_TRANSACTION_DISCOUNT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTransactionDiscountCheck checker = new HisTransactionDiscountCheck(param);
                valid = valid && IsNotNull(data);
                HIS_TRANSACTION_DISCOUNT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisTransactionDiscountDAO.Delete(data);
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

        internal bool DeleteList(List<HIS_TRANSACTION_DISCOUNT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisTransactionDiscountCheck checker = new HisTransactionDiscountCheck(param);
                List<HIS_TRANSACTION_DISCOUNT> listRaw = new List<HIS_TRANSACTION_DISCOUNT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisTransactionDiscountDAO.DeleteList(listData);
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
