using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisReceivingReport
{
    public partial class HisReceivingReportManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_RECEIVING_REPORT>> GetView(HisReceivingReportViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_RECEIVING_REPORT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_RECEIVING_REPORT> resultData = null;
                if (valid)
                {
                    resultData = new HisReceivingReportGet(param).GetView(filter);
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
