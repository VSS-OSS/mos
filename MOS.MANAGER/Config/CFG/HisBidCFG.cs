using System;

namespace MOS.MANAGER.Config
{
    public class HisBidCFG
    {
        private const string CONFIG_KEY_ALLOW_ZERO_AMOUNT_IMPORT = "MOS.HIS_BID.ALLOW_ZERO_AMOUNT_IMPORT";

        private static int? allowZeroAmountImport;
        public static bool ALLOW_ZERO_AMOUNT_IMPORT
        {
            get
            {
                if (!allowZeroAmountImport.HasValue)
                {
                    allowZeroAmountImport = ConfigUtil.GetIntConfig(CONFIG_KEY_ALLOW_ZERO_AMOUNT_IMPORT);
                }
                return allowZeroAmountImport.Value == 1;
            }
        }

        public static void Reload()
        {
            allowZeroAmountImport = ConfigUtil.GetIntConfig(CONFIG_KEY_ALLOW_ZERO_AMOUNT_IMPORT);
        }
    }
}
