using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceDefaultPaty
{
    public partial class HisServiceDefaultPatyManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_SERVICE_DEFAULT_PATY>> GetView(HisServiceDefaultPatyViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_SERVICE_DEFAULT_PATY>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_SERVICE_DEFAULT_PATY> resultData = null;
                if (valid)
                {
                    resultData = new HisServiceDefaultPatyGet(param).GetView(filter);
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
