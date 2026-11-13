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
        internal HisTransactionDiscountGet()
            : base()
        {

        }

        internal HisTransactionDiscountGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_TRANSACTION_DISCOUNT> Get(HisTransactionDiscountFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTransactionDiscountDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TRANSACTION_DISCOUNT GetById(long id)
        {
            try
            {
                return GetById(id, new HisTransactionDiscountFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TRANSACTION_DISCOUNT GetById(long id, HisTransactionDiscountFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTransactionDiscountDAO.GetById(id, filter.Query());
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
