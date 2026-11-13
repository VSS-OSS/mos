using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisRecordInspectionImp
{
    public partial class HisRecordInspectionImpManager : BusinessBase
    {
        public HisRecordInspectionImpManager()
            : base()
        {

        }

        public HisRecordInspectionImpManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<List<HIS_RECORD_INSPECTION_IMP>> Get(HisRecordInspectionImpFilterQuery filter)
        {
            ApiResultObject<List<HIS_RECORD_INSPECTION_IMP>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_RECORD_INSPECTION_IMP> resultData = null;
                if (valid)
                {
                    resultData = new HisRecordInspectionImpGet(param).Get(filter);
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
        public ApiResultObject<List<HIS_RECORD_INSPECTION_IMP>> CreateList(List<HIS_RECORD_INSPECTION_IMP> data)
        {
            ApiResultObject<List<HIS_RECORD_INSPECTION_IMP>> result = new ApiResultObject<List<HIS_RECORD_INSPECTION_IMP>>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                List<HIS_RECORD_INSPECTION_IMP> resultData = null;
                if (valid && new HisRecordInspectionImpCreate(param).CreateList(data))
                {
                    resultData = data;
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }
    }
}
