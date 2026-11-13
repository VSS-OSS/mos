using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequest
{
    partial class HisSupportRequestGet : BusinessBase
    {
        internal List<V_HIS_SUPPORT_REQUEST> GetView(HisSupportRequestViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSupportRequestDAO.GetView(filter.Query(), param);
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
