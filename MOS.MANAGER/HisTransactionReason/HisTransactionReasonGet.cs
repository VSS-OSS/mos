using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransactionReason
{
    partial class HisTransactionReasonGet : BusinessBase
    {
        internal HisTransactionReasonGet()
            : base()
        {

        }

        internal HisTransactionReasonGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_TRANSACTION_REASON> Get(HisTransactionReasonFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTransactionReasonDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TRANSACTION_REASON GetById(long id)
        {
            try
            {
                return GetById(id, new HisTransactionReasonFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TRANSACTION_REASON GetById(long id, HisTransactionReasonFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTransactionReasonDAO.GetById(id, filter.Query());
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
