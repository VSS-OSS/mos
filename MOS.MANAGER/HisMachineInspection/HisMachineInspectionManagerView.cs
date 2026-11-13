using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMachineInspection
{
    public partial class HisMachineInspectionManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_MACHINE_INSPECTION>> GetView(HisMachineInspectionViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_MACHINE_INSPECTION>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_MACHINE_INSPECTION> resultData = null;
                if (valid)
                {
                    resultData = new HisMachineInspectionGet(param).GetView(filter);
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
