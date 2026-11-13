using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCustomerSourceDt
{
    partial class HisCustomerSourceDtGet : BusinessBase
    {
        internal List<V_HIS_CUSTOMER_SOURCE_DT> GetView(HisCustomerSourceDtViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCustomerSourceDtDAO.GetView(filter.Query(), param);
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
