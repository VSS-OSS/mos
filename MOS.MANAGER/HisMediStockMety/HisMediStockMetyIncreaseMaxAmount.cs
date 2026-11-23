using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisMediStockMety
{
    partial class HisMediStockMetyIncreaseMaxAmount : BusinessBase
    {
        private Dictionary<long, decimal> recentIncreaseDic;

        internal HisMediStockMetyIncreaseMaxAmount()
            : base()
        {

        }

        internal HisMediStockMetyIncreaseMaxAmount(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        /// <summary>
        /// Tang so luong co so (ALERT_MAX_IN_STOCK) theo tung ID
        /// </summary>
        /// <param name="increaseDic"></param>
        /// <returns></returns>
        internal bool Run(Dictionary<long, decimal> increaseDic)
        {
            bool result = true;
            try
            {
                if (increaseDic != null && increaseDic.Count > 0)
                {
                    List<string> list = new List<string>();
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    foreach (long key in increaseDic.Keys)
                    {
                        string item = "UPDATE HIS_MEDI_STOCK_METY SET ALERT_MAX_IN_STOCK = NVL(ALERT_MAX_IN_STOCK, 0) + :" + SqlBind.AddP(dictionary, increaseDic[key]) + " WHERE ID = :" + SqlBind.AddP(dictionary, key);
                        list.Add(item);
                    }
                    if (IsNotNullOrEmpty(list) && !DAOWorker.SqlDAO.Execute(list, dictionary))
                    {
                        LogSystem.Warn("Tang so luong ALERT_MAX_IN_STOCK that bai.");
                        return false;
                    }
                    recentIncreaseDic = increaseDic;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                result = false;
            }
            return result;
        }

        internal void Rollback()
        {
            try
            {
                if (recentIncreaseDic == null || recentIncreaseDic.Count <= 0)
                {
                    return;
                }
                List<string> list = new List<string>();
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                foreach (long key in recentIncreaseDic.Keys)
                {
                    list.Add("UPDATE HIS_MEDI_STOCK_METY SET ALERT_MAX_IN_STOCK = NVL(ALERT_MAX_IN_STOCK, 0) - :" + SqlBind.AddP(dictionary, recentIncreaseDic[key]) + " WHERE ID = :" + SqlBind.AddP(dictionary, key));
                }
                if (!DAOWorker.SqlDAO.Execute(list, dictionary))
                {
                    LogSystem.Warn("Tang rollback so luong ALERT_MAX_IN_STOCK that bai. Sql:" + string.Join("; ", list));
                }
                recentIncreaseDic = null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
