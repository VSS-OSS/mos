using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCareLevel
{
    public partial class HisCareLevelManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_CARE_LEVEL>> GetView(HisCareLevelViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_CARE_LEVEL>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_CARE_LEVEL> resultData = null;
                if (valid)
                {
                    resultData = new HisCareLevelGet(param).GetView(filter);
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
