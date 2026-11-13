using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBltyPreparations
{
    partial class HisBltyPreparationsGet : BusinessBase
    {
        internal List<V_HIS_BLTY_PREPARATIONS> GetView(HisBltyPreparationsViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBltyPreparationsDAO.GetView(filter.Query(), param);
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
