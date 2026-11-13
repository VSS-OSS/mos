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
        internal V_HIS_HOLIDAY_POLICIES GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisHolidayPoliciesViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_HOLIDAY_POLICIES GetViewByCode(string code, HisHolidayPoliciesViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHolidayPoliciesDAO.GetViewByCode(code, filter.Query());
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
