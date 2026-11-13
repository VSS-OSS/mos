using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAtcGroup
{
    partial class HisAtcGroupGet : BusinessBase
    {
        internal List<V_HIS_ATC_GROUP> GetView(HisAtcGroupViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAtcGroupDAO.GetView(filter.Query(), param);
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
