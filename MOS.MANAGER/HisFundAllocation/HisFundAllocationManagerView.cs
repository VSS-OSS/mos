using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisFundAllocation
{
    public partial class HisFundAllocationManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_FUND_ALLOCATION>> GetView(HisFundAllocationViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_FUND_ALLOCATION>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_FUND_ALLOCATION> resultData = null;
                if (valid)
                {
                    resultData = new HisFundAllocationGet(param).GetView(filter);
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
