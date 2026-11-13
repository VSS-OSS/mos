using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBankOauth
{
    public partial class HisBankOauthManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_BANK_OAUTH>> GetView(HisBankOauthViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_BANK_OAUTH>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_BANK_OAUTH> resultData = null;
                if (valid)
                {
                    resultData = new HisBankOauthGet(param).GetView(filter);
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
