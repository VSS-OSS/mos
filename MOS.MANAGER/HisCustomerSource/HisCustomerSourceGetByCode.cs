using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCustomerSource
{
    partial class HisCustomerSourceGet : BusinessBase
    {
        internal HIS_CUSTOMER_SOURCE GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisCustomerSourceFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CUSTOMER_SOURCE GetByCode(string code, HisCustomerSourceFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCustomerSourceDAO.GetByCode(code, filter.Query());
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
