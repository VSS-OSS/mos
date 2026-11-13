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
        internal HIS_CURRENCY GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisCurrencyFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CURRENCY GetByCode(string code, HisCurrencyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCurrencyDAO.GetByCode(code, filter.Query());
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
