using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupplyOrder
{
    public partial class HisSupplyOrderManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_SUPPLY_ORDER>> GetView(HisSupplyOrderViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_SUPPLY_ORDER>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_SUPPLY_ORDER> resultData = null;
                if (valid)
                {
                    resultData = new HisSupplyOrderGet(param).GetView(filter);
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
