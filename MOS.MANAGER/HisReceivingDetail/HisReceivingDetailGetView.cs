using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisReceivingDetail
{
    partial class HisReceivingDetailGet : BusinessBase
    {
        internal List<V_HIS_RECEIVING_DETAIL> GetView(HisReceivingDetailViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisReceivingDetailDAO.GetView(filter.Query(), param);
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
