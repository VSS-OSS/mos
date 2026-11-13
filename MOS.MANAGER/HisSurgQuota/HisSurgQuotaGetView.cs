using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSurgQuota
{
    partial class HisSurgQuotaGet : BusinessBase
    {
        internal List<V_HIS_SURG_QUOTA> GetView(HisSurgQuotaViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSurgQuotaDAO.GetView(filter.Query(), param);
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
