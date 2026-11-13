using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisExpMedimateUsed
{
    public partial class HisExpMedimateUsedManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_EXP_MEDIMATE_USED>> GetView(HisExpMedimateUsedViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_EXP_MEDIMATE_USED>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_EXP_MEDIMATE_USED> resultData = null;
                if (valid)
                {
                    resultData = new HisExpMedimateUsedGet(param).GetView(filter);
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
