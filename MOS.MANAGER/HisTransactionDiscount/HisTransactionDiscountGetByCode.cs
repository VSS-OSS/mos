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
        internal HIS_TRANSACTION_DISCOUNT GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisTransactionDiscountFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TRANSACTION_DISCOUNT GetByCode(string code, HisTransactionDiscountFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTransactionDiscountDAO.GetByCode(code, filter.Query());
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
