using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHivGroupPatient
{
    public partial class HisHivGroupPatientManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_HIV_GROUP_PATIENT>> GetView(HisHivGroupPatientViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_HIV_GROUP_PATIENT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_HIV_GROUP_PATIENT> resultData = null;
                if (valid)
                {
                    resultData = new HisHivGroupPatientGet(param).GetView(filter);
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
