using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using SDA.EFMODEL.DataModels;
using SDA.Filter;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.Sda
{
    public class SdaProvinceManager : BusinessBase
    {
        public SdaProvinceManager()
            : base()
        {

        }

        public SdaProvinceManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<List<SDA_PROVINCE>> Get(SdaProvinceFilter filter)
        {
            ApiResultObject<List<SDA_PROVINCE>> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<SDA_PROVINCE> resultData = null;
                if (valid)
                {
                    resultData = new SdaProvinceGet(param).Get(filter);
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
