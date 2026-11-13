using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAncillaryServPaty
{
    public partial class HisAncillaryServPatyManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<V_HIS_ANCILLARY_SERV_PATY>> GetView(HisAncillaryServPatyViewFilterQuery filter)
        {
            ApiResultObject<List<V_HIS_ANCILLARY_SERV_PATY>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<V_HIS_ANCILLARY_SERV_PATY> resultData = null;
                if (valid)
                {
                    resultData = new HisAncillaryServPatyGet(param).GetView(filter);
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
