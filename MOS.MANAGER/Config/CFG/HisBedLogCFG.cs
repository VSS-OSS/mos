using System;

namespace MOS.MANAGER.Config
{
    public class HisBedLogCFG
    {
        private const string CFG_AUTO_DELETE_WHEN_DELETE_SERVICE_REQ = "MOS.HIS_BED_LOG.AUTO_DELETE_WHEN_DELETE_SERVICE_REQ";

        private static int? autoDeleteWhenDeleteServiceReq;
        public static bool AUTO_DELETE_WHEN_DELETE_SERVICE_REQ
        {
            get
            {
                if (!autoDeleteWhenDeleteServiceReq.HasValue)
                {
                    autoDeleteWhenDeleteServiceReq = ConfigUtil.GetIntConfig(CFG_AUTO_DELETE_WHEN_DELETE_SERVICE_REQ);
                }
                return autoDeleteWhenDeleteServiceReq.Value == 1;
            }
        }

        public static void Reload()
        {
            autoDeleteWhenDeleteServiceReq = ConfigUtil.GetIntConfig(CFG_AUTO_DELETE_WHEN_DELETE_SERVICE_REQ);
        }
    }
}
