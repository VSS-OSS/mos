using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    class HisSereServExtCFG
    {
        private const string AUTO_GATHER_DATA_SURG_DAY_CFG = "MOS.HIS_SERE_SERV_EXT.AUTO_GATHER_DATA_SURG.DAY";
        private const string ALLOW_GATHER_DATA_AND_FEE_WHEN_FINISH_CFG = "MOS.HIS_SERE_SERV_EXT.ALLOW_GATHER_DATA_AND_FEE_WHEN_FINISH";
        private const string ALLOW_SEND_ORDER_PACS_CDHA_CFG = "HIS.DESKTOP.HIS_SERE_SERV_EXT.ALLOW_DISPLAY_SEND_ORDER_PACS_CDHA";
        private static bool? AllowSendOrderPacs;

        private static int? AllowGatherDataAndFeeWhenFinish;
        private static int? DateAutoGatherDataSurg;
        public static int DATE_AUTO_GATHER_DATA_SURG_DAY
        {
            get
            {
                if (!DateAutoGatherDataSurg.HasValue)
                {
                    DateAutoGatherDataSurg = ConfigUtil.GetIntConfig(AUTO_GATHER_DATA_SURG_DAY_CFG);
                }
                return DateAutoGatherDataSurg.Value;
            }
        }
        public static int ALLOW_GATHER_DATA_AND_FEE_WHEN_FINISH
        {
            get
            {
                if (!AllowGatherDataAndFeeWhenFinish.HasValue)
                {
                    AllowGatherDataAndFeeWhenFinish = ConfigUtil.GetIntConfig(ALLOW_GATHER_DATA_AND_FEE_WHEN_FINISH_CFG);
                }
                return AllowGatherDataAndFeeWhenFinish.Value;
            }
        }

        public static bool ALLOW_SEND_ORDER_PACS_CDHA
        {
            get
            {
                if (!AllowSendOrderPacs.HasValue)
                {
                    AllowSendOrderPacs = ConfigUtil.GetIntConfig(ALLOW_SEND_ORDER_PACS_CDHA_CFG) == 1;
                }
                return AllowSendOrderPacs.Value;
            }
        }
      
        public static void Reload()
        {
            DateAutoGatherDataSurg = ConfigUtil.GetIntConfig(AUTO_GATHER_DATA_SURG_DAY_CFG);
            AllowGatherDataAndFeeWhenFinish = ConfigUtil.GetIntConfig(ALLOW_GATHER_DATA_AND_FEE_WHEN_FINISH_CFG);
            AllowSendOrderPacs = ConfigUtil.GetIntConfig(ALLOW_SEND_ORDER_PACS_CDHA_CFG) == 1;
        }
    }
}
