using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDepartmentExpeMaty
{
    public partial class HisDepartmentExpeMatyManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_DEPARTMENT_EXPE_MATY>> GetView(HisDepartmentExpeMatyViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_DEPARTMENT_EXPE_MATY>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_DEPARTMENT_EXPE_MATY> resultData = null;
                if (valid)
                {
                    resultData = new HisDepartmentExpeMatyGet(param).GetView(filter);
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
