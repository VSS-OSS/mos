using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisExpMestMetyReq
{
    partial class HisExpMestMetyReqDecreaseDdAmount : BusinessBase
    {
        private Dictionary<long, decimal> recentDecreaseDic;

        internal HisExpMestMetyReqDecreaseDdAmount()
            : base()
        {

        }

        internal HisExpMestMetyReqDecreaseDdAmount(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        /// <summary>
        /// Tang so luong da duyet (DD_AMOUNT) theo tung ID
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
                        string sql = "UPDATE HIS_EXP_MEST_METY_REQ SET DD_AMOUNT = NVL(DD_AMOUNT, 0) - :" + SqlBind.AddP(sqlParams, decreaseDic[k]) + " WHERE ID = :" + SqlBind.AddP(sqlParams, k);
                        sqls.Add(sql);
                    }

                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        LogSystem.Warn("Giam so luong DD_AMOUNT that bai.");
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
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    foreach (long k in this.recentDecreaseDic.Keys)
                    {
                        sqls.Add("UPDATE HIS_EXP_MEST_METY_REQ SET DD_AMOUNT = NVL(DD_AMOUNT, 0) + :" + SqlBind.AddP(sqlParams, this.recentDecreaseDic[k]) + " WHERE ID = :" + SqlBind.AddP(sqlParams, k));
                    }
                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        LogSystem.Warn("Tang rollback so luong DD_AMOUNT that bai. Sql:" + string.Join("; ", sqls));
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
