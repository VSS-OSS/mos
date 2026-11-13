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
        internal List<V_HIS_SERVICE_DEFAULT_PATY> GetView(HisServiceDefaultPatyViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisServiceDefaultPatyDAO.GetView(filter.Query(), param);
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
