using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisMediStockMaty
{
    partial class HisMediStockMatyDecreaseMaxAmount : BusinessBase
    {
        private Dictionary<long, decimal> recentDecreaseDic;

        internal HisMediStockMatyDecreaseMaxAmount()
            : base()
        {

        }

        internal HisMediStockMatyDecreaseMaxAmount(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        /// <summary>
        /// Giam so luong co so (ALERT_MAX_IN_STOCK) theo tung ID
        /// </summary>
        /// <param name="decreaseDic"></param>
        /// <returns></returns>
        internal bool Run(Dictionary<long, decimal> decreaseDic)
        {
            bool result = true;
            try
            {
                if (decreaseDic != null && decreaseDic.Count > 0)
                {
                    List<string> list = new List<string>();
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    foreach (long key in decreaseDic.Keys)
                    {
                        string item = "UPDATE HIS_MEDI_STOCK_MATY SET ALERT_MAX_IN_STOCK = NVL(ALERT_MAX_IN_STOCK, 0) - :" + SqlBind.AddP(dictionary, decreaseDic[key]) + " WHERE ID = :" + SqlBind.AddP(dictionary, key);
                        list.Add(item);
                    }
                    if (IsNotNullOrEmpty(list) && !DAOWorker.SqlDAO.Execute(list, dictionary))
                    {
                        LogSystem.Warn("Giam so luong ALERT_MAX_IN_STOCK that bai.");
                        return false;
                    }
                    recentDecreaseDic = decreaseDic;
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
                if (recentDecreaseDic == null || recentDecreaseDic.Count <= 0)
                {
                    return;
                }
                List<string> list = new List<string>();
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                foreach (long key in recentDecreaseDic.Keys)
                {
                    list.Add("UPDATE HIS_MEDI_STOCK_MATY SET ALERT_MAX_IN_STOCK = NVL(ALERT_MAX_IN_STOCK, 0) + :" + SqlBind.AddP(dictionary, recentDecreaseDic[key]) + " WHERE ID = :" + SqlBind.AddP(dictionary, key));
                }
                if (!DAOWorker.SqlDAO.Execute(list, dictionary))
                {
                    LogSystem.Warn("Tang rollback so luong ALERT_MAX_IN_STOCK that bai. Sql:" + string.Join("; ", list));
                }
                recentDecreaseDic = null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
