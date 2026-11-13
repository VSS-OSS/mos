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
        internal V_HIS_CUSTOMER_SOURCE_DT GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisCustomerSourceDtViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_CUSTOMER_SOURCE_DT GetViewByCode(string code, HisCustomerSourceDtViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCustomerSourceDtDAO.GetViewByCode(code, filter.Query());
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
