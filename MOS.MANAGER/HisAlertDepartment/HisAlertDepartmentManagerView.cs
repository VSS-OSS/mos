using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAlertDepartment
{
    public partial class HisAlertDepartmentManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_ALERT_DEPARTMENT>> GetView(HisAlertDepartmentViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_ALERT_DEPARTMENT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_ALERT_DEPARTMENT> resultData = null;
                if (valid)
                {
                    resultData = new HisAlertDepartmentGet(param).GetView(filter);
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
