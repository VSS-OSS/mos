using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisProductInfo
{
    partial class HisProductInfoGet : BusinessBase
    {
        internal List<V_HIS_PRODUCT_INFO> GetView(HisProductInfoViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisProductInfoDAO.GetView(filter.Query(), param);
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
