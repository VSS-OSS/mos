using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHolidayPolicies
{
    public partial class HisHolidayPoliciesManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_HOLIDAY_POLICIES>> GetView(HisHolidayPoliciesViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_HOLIDAY_POLICIES>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_HOLIDAY_POLICIES> resultData = null;
                if (valid)
                {
                    resultData = new HisHolidayPoliciesGet(param).GetView(filter);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }
    }
}
