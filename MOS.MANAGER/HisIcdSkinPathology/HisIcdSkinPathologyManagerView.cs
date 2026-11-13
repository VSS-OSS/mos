using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisIcdSkinPathology
{
    public partial class HisIcdSkinPathologyManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_ICD_SKIN_PATHOLOGY>> GetView(HisIcdSkinPathologyViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_ICD_SKIN_PATHOLOGY>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_ICD_SKIN_PATHOLOGY> resultData = null;
                if (valid)
                {
                    resultData = new HisIcdSkinPathologyGet(param).GetView(filter);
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
