using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using SDA.EFMODEL.DataModels;
using SDA.Filter;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.Sda
{
    public class SdaCommuneManager : BusinessBase
    {
        public SdaCommuneManager()
            : base()
        {

        }

        public SdaCommuneManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<List<SDA_COMMUNE>> Get(SdaCommuneFilter filter)
        {
            ApiResultObject<List<SDA_COMMUNE>> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<SDA_COMMUNE> resultData = null;
                if (valid)
                {
                    resultData = new SdaCommuneGet(param).Get(filter);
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
