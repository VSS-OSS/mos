using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceTesa
{
    partial class HisServiceTesaGet : BusinessBase
    {
        internal List<V_HIS_SERVICE_TESA> GetView(HisServiceTesaViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisServiceTesaDAO.GetView(filter.Query(), param);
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
