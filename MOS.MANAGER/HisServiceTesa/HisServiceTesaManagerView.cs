using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceTesa
{
    public partial class HisServiceTesaManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_SERVICE_TESA>> GetView(HisServiceTesaViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_SERVICE_TESA>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_SERVICE_TESA> resultData = null;
                if (valid)
                {
                    resultData = new HisServiceTesaGet(param).GetView(filter);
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
