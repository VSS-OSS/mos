using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsInteractionLog
{
    public partial class HisMimsInteractionLogManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_MIMS_INTERACTION_LOG>> GetView(HisMimsInteractionLogViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_MIMS_INTERACTION_LOG>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_MIMS_INTERACTION_LOG> resultData = null;
                if (valid)
                {
                    resultData = new HisMimsInteractionLogGet(param).GetView(filter);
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
