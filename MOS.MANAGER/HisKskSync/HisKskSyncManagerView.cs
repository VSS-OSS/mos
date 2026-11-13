using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskSync
{
    public partial class HisKskSyncManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_KSK_SYNC>> GetView(HisKskSyncViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_KSK_SYNC>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                // Validate: ngay ket luan 'tu' phai <= 'den'
                if (valid && filter.CONCLUSION_TIME_FROM.HasValue && filter.CONCLUSION_TIME_TO.HasValue
                    && filter.CONCLUSION_TIME_FROM.Value > filter.CONCLUSION_TIME_TO.Value)
                {
                    param.Messages.Add("Ngay ket luan 'tu' phai nho hon hoac bang 'den'");
                    valid = false;
                }
                List<V_HIS_KSK_SYNC> resultData = null;
                if (valid)
                {
                    resultData = new HisKskSyncGet(param).GetView(filter);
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
