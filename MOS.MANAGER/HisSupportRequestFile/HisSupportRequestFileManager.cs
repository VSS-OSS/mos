using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequestFile
{
    public partial class HisSupportRequestFileManager : BusinessBase
    {
        public HisSupportRequestFileManager()
            : base()
        {

        }

        public HisSupportRequestFileManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<List<HIS_SUPPORT_REQUEST_FILE>> Get(HisSupportRequestFileFilterQuery filter)
        {
            ApiResultObject<List<HIS_SUPPORT_REQUEST_FILE>> result = new ApiResultObject<List<HIS_SUPPORT_REQUEST_FILE>>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                List<HIS_SUPPORT_REQUEST_FILE> resultData = null;
                if (valid)
                {
                    resultData = new HisSupportRequestFileGetByUser(param).Run(filter);
                }
                result = this.PackResult(resultData, resultData != null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }
    }
}
