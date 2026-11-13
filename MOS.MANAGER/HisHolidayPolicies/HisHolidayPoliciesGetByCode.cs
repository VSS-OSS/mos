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
        internal HIS_HOLIDAY_POLICIES GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisHolidayPoliciesFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_HOLIDAY_POLICIES GetByCode(string code, HisHolidayPoliciesFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHolidayPoliciesDAO.GetByCode(code, filter.Query());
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
