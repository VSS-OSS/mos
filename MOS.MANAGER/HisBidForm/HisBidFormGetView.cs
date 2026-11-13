using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidForm
{
    partial class HisBidFormGet : BusinessBase
    {
        internal List<V_HIS_BID_FORM> GetView(HisBidFormViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBidFormDAO.GetView(filter.Query(), param);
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
