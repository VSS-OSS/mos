using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSurgQuotaDetail
{
    partial class HisSurgQuotaDetailGet : BusinessBase
    {
        internal List<V_HIS_SURG_QUOTA_DETAIL> GetView(HisSurgQuotaDetailViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSurgQuotaDetailDAO.GetView(filter.Query(), param);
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
