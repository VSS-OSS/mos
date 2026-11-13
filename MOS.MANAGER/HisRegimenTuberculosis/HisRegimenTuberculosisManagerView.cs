using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisRegimenTuberculosis
{
    public partial class HisRegimenTuberculosisManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_REGIMEN_TUBERCULOSIS>> GetView(HisRegimenTuberculosisViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_REGIMEN_TUBERCULOSIS>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_REGIMEN_TUBERCULOSIS> resultData = null;
                if (valid)
                {
                    resultData = new HisRegimenTuberculosisGet(param).GetView(filter);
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
