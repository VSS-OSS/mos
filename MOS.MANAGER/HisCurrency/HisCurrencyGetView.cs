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
        internal List<V_HIS_CURRENCY> GetView(HisCurrencyViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCurrencyDAO.GetView(filter.Query(), param);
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
