using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidForm
{
    public partial class HisBidFormManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_BID_FORM>> GetView(HisBidFormViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_BID_FORM>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_BID_FORM> resultData = null;
                if (valid)
                {
                    resultData = new HisBidFormGet(param).GetView(filter);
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
