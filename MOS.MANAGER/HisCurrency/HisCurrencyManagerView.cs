using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCurrency
{
    public partial class HisCurrencyManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_CURRENCY>> GetView(HisCurrencyViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_CURRENCY>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_CURRENCY> resultData = null;
                if (valid)
                {
                    resultData = new HisCurrencyGet(param).GetView(filter);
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
