using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransactionPayform
{
    public partial class HisTransactionPayformManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_TRANSACTION_PAYFORM>> GetView(HisTransactionPayformViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_TRANSACTION_PAYFORM>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_TRANSACTION_PAYFORM> resultData = null;
                if (valid)
                {
                    resultData = new HisTransactionPayformGet(param).GetView(filter);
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
