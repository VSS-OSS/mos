using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCareLevel
{
    partial class HisCareLevelGet : BusinessBase
    {
        internal List<V_HIS_CARE_LEVEL> GetView(HisCareLevelViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCareLevelDAO.GetView(filter.Query(), param);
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
