using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAlertReceive
{
    public partial class HisAlertReceiveManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_ALERT_RECEIVE>> GetView(HisAlertReceiveViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_ALERT_RECEIVE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_ALERT_RECEIVE> resultData = null;
                if (valid)
                {
                    resultData = new HisAlertReceiveGet(param).GetView(filter);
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
