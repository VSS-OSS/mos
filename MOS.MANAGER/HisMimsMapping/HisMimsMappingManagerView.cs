using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsMapping
{
    public partial class HisMimsMappingManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_MIMS_MAPPING>> GetView(HisMimsMappingViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_MIMS_MAPPING>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_MIMS_MAPPING> resultData = null;
                if (valid)
                {
                    resultData = new HisMimsMappingGet(param).GetView(filter);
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
