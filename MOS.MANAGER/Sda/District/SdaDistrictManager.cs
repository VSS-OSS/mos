using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using SDA.EFMODEL.DataModels;
using SDA.Filter;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.Sda
{
    public class SdaDistrictManager : BusinessBase
    {
        public SdaDistrictManager()
            : base()
        {

        }

        public SdaDistrictManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<List<SDA_DISTRICT>> Get(SdaDistrictFilter filter)
        {
            ApiResultObject<List<SDA_DISTRICT>> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<SDA_DISTRICT> resultData = null;
                if (valid)
                {
                    resultData = new SdaDistrictGet(param).Get(filter);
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
