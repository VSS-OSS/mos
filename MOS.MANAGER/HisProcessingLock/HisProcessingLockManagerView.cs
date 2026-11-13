using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisProcessingLock
{
    public partial class HisProcessingLockManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_PROCESSING_LOCK>> GetView(HisProcessingLockViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_PROCESSING_LOCK>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_PROCESSING_LOCK> resultData = null;
                if (valid)
                {
                    resultData = new HisProcessingLockGet(param).GetView(filter);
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
