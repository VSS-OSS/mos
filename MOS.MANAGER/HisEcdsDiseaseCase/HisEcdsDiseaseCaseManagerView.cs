using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisEcdsDiseaseCase
{
    public partial class HisEcdsDiseaseCaseManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_ECDS_DISEASE_CASE>> GetView(HisEcdsDiseaseCaseViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_ECDS_DISEASE_CASE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_ECDS_DISEASE_CASE> resultData = null;
                if (valid)
                {
                    resultData = new HisEcdsDiseaseCaseGet(param).GetView(filter);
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
