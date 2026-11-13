using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSurgQuota
{
    public partial class HisSurgQuotaManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_SURG_QUOTA>> GetView(HisSurgQuotaViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_SURG_QUOTA>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_SURG_QUOTA> resultData = null;
                if (valid)
                {
                    resultData = new HisSurgQuotaGet(param).GetView(filter);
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
