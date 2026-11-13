using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHemodialysisSchedule
{
    public partial class HisHemodialysisScheduleManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_HEMODIALYSIS_SCHEDULE>> GetView(HisHemodialysisScheduleViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_HEMODIALYSIS_SCHEDULE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_HEMODIALYSIS_SCHEDULE> resultData = null;
                if (valid)
                {
                    resultData = new HisHemodialysisScheduleGet(param).GetView(filter);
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
