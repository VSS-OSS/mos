using Inventec.Common.Logging;
using System;

namespace MOS.MANAGER.Config
{
    class HisServiceCodeCFG
    {
        private const string SERVICE_CODE_OPTION_CFG = "MOS.HIS_SERVICE.SERVICE_CODE_OPTION";

        private static int? serviceCodeOption;
        public static int SERVICE_CODE_OPTION
        {
            get
            {
                if (!serviceCodeOption.HasValue)
                {
                    serviceCodeOption = ConfigUtil.GetIntConfig(SERVICE_CODE_OPTION_CFG);
                }
                return serviceCodeOption.Value;
            }
        }

        public static void Reload()
        {
            serviceCodeOption = ConfigUtil.GetIntConfig(SERVICE_CODE_OPTION_CFG);
        }
    }
}
