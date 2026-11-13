using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransactionPayform
{
    partial class HisTransactionPayformGet : BusinessBase
    {
        internal HisTransactionPayformGet()
            : base()
        {

        }

        internal HisTransactionPayformGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_TRANSACTION_PAYFORM> Get(HisTransactionPayformFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTransactionPayformDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TRANSACTION_PAYFORM GetById(long id)
        {
            try
            {
                return GetById(id, new HisTransactionPayformFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TRANSACTION_PAYFORM GetById(long id, HisTransactionPayformFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTransactionPayformDAO.GetById(id, filter.Query());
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
