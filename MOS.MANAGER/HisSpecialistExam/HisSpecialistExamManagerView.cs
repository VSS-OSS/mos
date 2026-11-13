using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSpecialistExam
{
    public partial class HisSpecialistExamManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_SPECIALIST_EXAM>> GetView(HisSpecialistExamViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_SPECIALIST_EXAM>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_SPECIALIST_EXAM> resultData = null;
                if (valid)
                {
                    resultData = new HisSpecialistExamGet(param).GetView(filter);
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
