using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAppointment
{
    public partial class HisAppointmentManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_APPOINTMENT>> GetView(HisAppointmentViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_APPOINTMENT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_APPOINTMENT> resultData = null;
                if (valid)
                {
                    resultData = new HisAppointmentGet(param).GetView(filter);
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
