using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPatientPackageDt
{
    public partial class HisPatientPackageDtManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_PATIENT_PACKAGE_DT>> GetView(HisPatientPackageDtViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_PATIENT_PACKAGE_DT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_PATIENT_PACKAGE_DT> resultData = null;
                if (valid)
                {
                    resultData = new HisPatientPackageDtGet(param).GetView(filter);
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
