using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    public class HisQD130BytCFG
    {
        private const string CONNECTION_INFO__QD_130_BYT_CFG = "HIS.QD_130_BYT.CONNECTION_INFO";

        public static string ConnectionInfoQd130Byt(long branchId)
        {
            string result = "";
            try
            {
                List<HIS_CONFIG> configs = Loader.GetConfig(CONNECTION_INFO__QD_130_BYT_CFG, branchId);
                if (configs != null && configs.Count > 0)
                {
                    HIS_CONFIG config = configs.Where(o => o.BRANCH_ID == branchId).FirstOrDefault();
                    if (config == null)
                    {
                        config = configs.Where(o => !o.BRANCH_ID.HasValue).FirstOrDefault();
                    }

                    if (config != null)
                    {
                        result = !String.IsNullOrWhiteSpace(config.VALUE) ? config.VALUE : config.DEFAULT_VALUE;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        public static void Reload()
        {
        }
    }
}
