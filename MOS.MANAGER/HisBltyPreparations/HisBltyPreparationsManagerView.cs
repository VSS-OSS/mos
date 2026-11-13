using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBltyPreparations
{
    public partial class HisBltyPreparationsManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_BLTY_PREPARATIONS>> GetView(HisBltyPreparationsViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_BLTY_PREPARATIONS>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_BLTY_PREPARATIONS> resultData = null;
                if (valid)
                {
                    resultData = new HisBltyPreparationsGet(param).GetView(filter);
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
