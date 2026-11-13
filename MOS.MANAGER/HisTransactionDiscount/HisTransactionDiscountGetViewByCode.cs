using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransactionDiscount
{
    partial class HisTransactionDiscountGet : BusinessBase
    {
        internal V_HIS_TRANSACTION_DISCOUNT GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisTransactionDiscountViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_TRANSACTION_DISCOUNT GetViewByCode(string code, HisTransactionDiscountViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTransactionDiscountDAO.GetViewByCode(code, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
