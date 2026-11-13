using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidMatyAdjust
{
    public partial class HisBidMatyAdjustManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_BID_MATY_ADJUST>> GetView(HisBidMatyAdjustViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_BID_MATY_ADJUST>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_BID_MATY_ADJUST> resultData = null;
                if (valid)
                {
                    resultData = new HisBidMatyAdjustGet(param).GetView(filter);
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
