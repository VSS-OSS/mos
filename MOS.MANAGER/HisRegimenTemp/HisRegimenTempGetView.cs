using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisRegimenTemp
{
    partial class HisRegimenTempGet : BusinessBase
    {
        internal List<V_HIS_REGIMEN_TEMP> GetView(HisRegimenTempViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisRegimenTempDAO.GetView(filter.Query(), param);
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
