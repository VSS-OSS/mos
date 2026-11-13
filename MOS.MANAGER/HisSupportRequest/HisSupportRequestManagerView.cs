using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequest
{
    public partial class HisSupportRequestManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<HisSupportRequestViewResultSDO> GetView(HisSupportRequestViewFilterQuery filter)
        {
            ApiResultObject<HisSupportRequestViewResultSDO> result = new ApiResultObject<HisSupportRequestViewResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HisSupportRequestViewResultSDO resultData = null;
                if (valid)
                {
                    resultData = new HisSupportRequestGetViewByUser(param).Run(filter);
                }
                result = this.PackResult(resultData, resultData != null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }
    }
}
