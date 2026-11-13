using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCareerTitle
{
    public partial class HisCareerTitleManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_CAREER_TITLE>> GetView(HisCareerTitleViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_CAREER_TITLE>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_CAREER_TITLE> resultData = null;
                if (valid)
                {
                    resultData = new HisCareerTitleGet(param).GetView(filter);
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
