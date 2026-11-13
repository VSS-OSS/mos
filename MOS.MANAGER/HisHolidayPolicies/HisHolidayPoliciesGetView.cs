using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHolidayPolicies
{
    partial class HisHolidayPoliciesGet : BusinessBase
    {
        internal List<V_HIS_HOLIDAY_POLICIES> GetView(HisHolidayPoliciesViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHolidayPoliciesDAO.GetView(filter.Query(), param);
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
