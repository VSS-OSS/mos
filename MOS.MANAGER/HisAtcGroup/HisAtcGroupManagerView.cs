using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAtcGroup
{
    public partial class HisAtcGroupManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_ATC_GROUP>> GetView(HisAtcGroupViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_ATC_GROUP>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_ATC_GROUP> resultData = null;
                if (valid)
                {
                    resultData = new HisAtcGroupGet(param).GetView(filter);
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
