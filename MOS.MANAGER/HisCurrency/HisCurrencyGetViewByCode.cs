using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCurrency
{
    partial class HisCurrencyGet : BusinessBase
    {
        internal V_HIS_CURRENCY GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisCurrencyViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_CURRENCY GetViewByCode(string code, HisCurrencyViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCurrencyDAO.GetViewByCode(code, filter.Query());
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
