using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisExpMestReason;
using MOS.MANAGER.HisExpMestType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    public class HisExpMestMedicineCFG
    {
        public static long PHASE_OPTION_MORNING = 1;
        public static long PHASE_OPTION_NOON = 2;
        public static long PHASE_OPTION_AFTERNOON = 3;
        public static long PHASE_OPTION_EVENING = 4;


        public static void Reload()
        {
        }
    }
}
