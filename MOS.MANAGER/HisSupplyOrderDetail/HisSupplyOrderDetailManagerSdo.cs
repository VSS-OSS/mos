using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupplyOrderDetail
{
    public partial class HisSupplyOrderDetailManager : BusinessBase
    {
        /// <summary>
        /// Dong don kem ten mat hang va luong da ve / da nhap (api/HisSupplyOrderDetail/Get). Bat buoc loc theo don
        /// </summary>
        [Logger]
        public ApiResultObject<List<HisSupplyOrderDetailSDO>> GetSdo(HisSupplyOrderDetailFilterQuery filter)
        {
            ApiResultObject<List<HisSupplyOrderDetailSDO>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HisSupplyOrderDetailSDO> resultData = null;
                if (valid)
                {
                    List<long> orderIds = new List<long>();
                    if (filter.SUPPLY_ORDER_ID.HasValue)
                    {
                        orderIds.Add(filter.SUPPLY_ORDER_ID.Value);
                    }
                    if (filter.SUPPLY_ORDER_IDs != null)
                    {
                        orderIds.AddRange(filter.SUPPLY_ORDER_IDs);
                    }
                    resultData = HisSupplyOrderDetailUtil.GetDetailSDOs(orderIds.Distinct().ToList());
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
