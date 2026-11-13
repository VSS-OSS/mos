using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPreparationsBlood
{
    public partial class HisPreparationsBloodManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_PREPARATIONS_BLOOD>> GetView(HisPreparationsBloodViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_PREPARATIONS_BLOOD>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_PREPARATIONS_BLOOD> resultData = null;
                if (valid)
                {
                    resultData = new HisPreparationsBloodGet(param).GetView(filter);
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
