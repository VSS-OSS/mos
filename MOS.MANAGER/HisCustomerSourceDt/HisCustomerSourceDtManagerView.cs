using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCustomerSourceDt
{
    public partial class HisCustomerSourceDtManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_CUSTOMER_SOURCE_DT>> GetView(HisCustomerSourceDtViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_CUSTOMER_SOURCE_DT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_CUSTOMER_SOURCE_DT> resultData = null;
                if (valid)
                {
                    resultData = new HisCustomerSourceDtGet(param).GetView(filter);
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
