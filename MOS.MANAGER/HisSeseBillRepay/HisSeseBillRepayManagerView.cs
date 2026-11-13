using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSeseBillRepay
{
    public partial class HisSeseBillRepayManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_SESE_BILL_REPAY>> GetView(HisSeseBillRepayViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_SESE_BILL_REPAY>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_SESE_BILL_REPAY> resultData = null;
                if (valid)
                {
                    resultData = new HisSeseBillRepayGet(param).GetView(filter);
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
