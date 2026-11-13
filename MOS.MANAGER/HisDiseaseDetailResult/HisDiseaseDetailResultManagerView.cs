using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDiseaseDetailResult
{
    public partial class HisDiseaseDetailResultManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_DISEASE_DETAIL_RESULT>> GetView(HisDiseaseDetailResultViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_DISEASE_DETAIL_RESULT>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_DISEASE_DETAIL_RESULT> resultData = null;
                if (valid)
                {
                    resultData = new HisDiseaseDetailResultGet(param).GetView(filter);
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
