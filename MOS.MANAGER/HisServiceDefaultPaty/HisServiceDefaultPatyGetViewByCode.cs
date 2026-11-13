using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceDefaultPaty
{
    partial class HisServiceDefaultPatyGet : BusinessBase
    {
        internal V_HIS_SERVICE_DEFAULT_PATY GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisServiceDefaultPatyViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_SERVICE_DEFAULT_PATY GetViewByCode(string code, HisServiceDefaultPatyViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisServiceDefaultPatyDAO.GetViewByCode(code, filter.Query());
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
