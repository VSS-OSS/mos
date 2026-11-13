using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTuberculosisTreat
{
    public partial class HisTuberculosisTreatManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_TUBERCULOSIS_TREAT>> GetView(HisTuberculosisTreatViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_TUBERCULOSIS_TREAT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_TUBERCULOSIS_TREAT> resultData = null;
                if (valid)
                {
                    resultData = new HisTuberculosisTreatGet(param).GetView(filter);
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
