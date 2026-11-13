using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisLocationNode
{
    public partial class HisLocationNodeManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_LOCATION_NODE>> GetView(HisLocationNodeViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_LOCATION_NODE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_LOCATION_NODE> resultData = null;
                if (valid)
                {
                    resultData = new HisLocationNodeGet(param).GetView(filter);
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
