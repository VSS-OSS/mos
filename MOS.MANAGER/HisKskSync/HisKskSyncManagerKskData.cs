using Inventec.Core;
using Inventec.Common.Logging;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;

namespace MOS.MANAGER.HisKskSync
{
    public partial class HisKskSyncManager : BusinessBase
    {
        /// <summary>
        /// Lay du lieu tong hop cua ho so KSK (theo SERVICE_REQ_ID/IDs hoac TREATMENT_ID/IDs).
        /// Tra ve tat ca cac bang lien quan toi KSK (tru V_HIS_BABY).
        /// </summary>
        [Logger]
        public ApiResultObject<HisKskDataSDO> GetKskData(HisKskDataFilterQuery filter)
        {
            ApiResultObject<HisKskDataSDO> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                HisKskDataSDO resultData = null;
                if (valid)
                {
                    resultData = new HisKskDataGet(param).Get(filter);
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
    }
}
