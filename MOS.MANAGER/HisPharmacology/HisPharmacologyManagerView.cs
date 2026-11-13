using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPharmacology
{
    public partial class HisPharmacologyManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_PHARMACOLOGY>> GetView(HisPharmacologyViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_PHARMACOLOGY>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_PHARMACOLOGY> resultData = null;
                if (valid)
                {
                    resultData = new HisPharmacologyGet(param).GetView(filter);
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
