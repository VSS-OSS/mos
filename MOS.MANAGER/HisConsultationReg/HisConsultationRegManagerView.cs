using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisConsultationReg
{
    public partial class HisConsultationRegManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_CONSULTATION_REG>> GetView(HisConsultationRegViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_CONSULTATION_REG>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_CONSULTATION_REG> resultData = null;
                if (valid)
                {
                    resultData = new HisConsultationRegGet(param).GetView(filter);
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
