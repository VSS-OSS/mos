using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSereNmse
{
    public partial class HisSereNmseManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_SERE_NMSE>> GetView(HisSereNmseViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_SERE_NMSE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_SERE_NMSE> resultData = null;
                if (valid)
                {
                    resultData = new HisSereNmseGet(param).GetView(filter);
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
