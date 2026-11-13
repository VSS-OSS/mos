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
        internal HIS_CUSTOMER_SOURCE_DT GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisCustomerSourceDtFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CUSTOMER_SOURCE_DT GetByCode(string code, HisCustomerSourceDtFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCustomerSourceDtDAO.GetByCode(code, filter.Query());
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
