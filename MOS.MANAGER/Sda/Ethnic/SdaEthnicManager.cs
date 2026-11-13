using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using SDA.EFMODEL.DataModels;
using SDA.Filter;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.Sda
{
    public class SdaEthnicManager : BusinessBase
    {
        public SdaEthnicManager()
            : base()
        {

        }

        public SdaEthnicManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<List<SDA_ETHNIC>> Get(SdaEthnicFilter filter)
        {
            ApiResultObject<List<SDA_ETHNIC>> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<SDA_ETHNIC> resultData = null;
                if (valid)
                {
                    resultData = new SdaEthnicGet(param).Get(filter);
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
