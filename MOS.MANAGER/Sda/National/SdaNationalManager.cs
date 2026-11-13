using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using SDA.EFMODEL.DataModels;
using SDA.Filter;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.Sda
{
    public class SdaNationalManager : BusinessBase
    {
        public SdaNationalManager()
            : base()
        {

        }

        public SdaNationalManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<List<SDA_NATIONAL>> Get(SdaNationalFilter filter)
        {
            ApiResultObject<List<SDA_NATIONAL>> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<SDA_NATIONAL> resultData = null;
                if (valid)
                {
                    resultData = new SdaNationalGet(param).Get(filter);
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
