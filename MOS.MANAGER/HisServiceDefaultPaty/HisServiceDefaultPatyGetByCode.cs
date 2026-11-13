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
        internal HIS_SERVICE_DEFAULT_PATY GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisServiceDefaultPatyFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERVICE_DEFAULT_PATY GetByCode(string code, HisServiceDefaultPatyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisServiceDefaultPatyDAO.GetByCode(code, filter.Query());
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
