using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDhst
{
    public partial class HisDhstManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_DHST_1>> GetView1(HisDhstView1FilterQuery filter)
        {
            ApiResultObject<List<V_HIS_DHST_1>> result = null;

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_DHST_1> resultData = null;
                if (valid)
                {
                    resultData = new HisDhstGet(param).GetView1(filter);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<V_HIS_DHST_1> GetLastByPatient(long PatientId)
        {
            ApiResultObject<V_HIS_DHST_1> result = null;

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(PatientId);
                V_HIS_DHST_1 resultData = null;
                if (valid)
                {
                    resultData = new HisDhstGet(param).GetLastByPatient(PatientId);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }
    }
}
