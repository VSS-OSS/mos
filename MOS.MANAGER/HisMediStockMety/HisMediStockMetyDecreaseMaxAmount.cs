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
    partial class HisMediStockMetyDecreaseMaxAmount : BusinessBase
    {
        private Dictionary<long, decimal> recentDecreaseDic;

        internal HisMediStockMetyDecreaseMaxAmount()
            : base()
        {

        }

        internal HisMediStockMetyDecreaseMaxAmount(CommonParam paramUpdate)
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
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    foreach (long k in decreaseDic.Keys)
                    {
                        string sql = "UPDATE HIS_MEDI_STOCK_METY SET ALERT_MAX_IN_STOCK = NVL(ALERT_MAX_IN_STOCK, 0) - :" + SqlBind.AddP(sqlParams, decreaseDic[k]) + " WHERE ID = :" + SqlBind.AddP(sqlParams, k);
                        sqls.Add(sql);
                    }

                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        LogSystem.Warn("Giam so luong ALERT_MAX_IN_STOCK that bai.");
                        return false;
                    }
                    this.recentDecreaseDic = decreaseDic;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal void Rollback()
        {
            try
            {
                if (this.recentDecreaseDic != null && this.recentDecreaseDic.Count > 0)
                {
                    //Doi khoi BEGIN...END sang List<string> + Dictionary: DAO chay tung cau, bind theo ten
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    foreach (long k in this.recentDecreaseDic.Keys)
                    {
                        sqls.Add("UPDATE HIS_MEDI_STOCK_METY SET ALERT_MAX_IN_STOCK = NVL(ALERT_MAX_IN_STOCK, 0) + :" + SqlBind.AddP(sqlParams, this.recentDecreaseDic[k]) + " WHERE ID = :" + SqlBind.AddP(sqlParams, k));
                    }
                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        LogSystem.Warn("Tang rollback so luong ALERT_MAX_IN_STOCK that bai. Sql:" + string.Join("; ", sqls));
                    }
                    this.recentDecreaseDic = null; //tranh truong hop goi rollback 2 lan
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
