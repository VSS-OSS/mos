using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisExpMestMatyReq
{
    partial class HisExpMestMatyReqIncreaseDdAmount : BusinessBase
    {
        private Dictionary<long, decimal> recentIncreaseDic;

        internal HisExpMestMatyReqIncreaseDdAmount()
            : base()
        {

        }

        internal HisExpMestMatyReqIncreaseDdAmount(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        /// <summary>
        /// Tang so luong da duyet (DD_AMOUNT) theo tung ID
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
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    foreach (long k in increaseDic.Keys)
                    {
                        string sql = "UPDATE HIS_EXP_MEST_MATY_REQ SET DD_AMOUNT = NVL(DD_AMOUNT, 0) + :" + SqlBind.AddP(sqlParams, increaseDic[k]) + " WHERE ID = :" + SqlBind.AddP(sqlParams, k);
                        sqls.Add(sql);
                    }

                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        LogSystem.Warn("Tang so luong DD_AMOUNT that bai.");
                        return false;
                    }
                    this.recentIncreaseDic = increaseDic;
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
                if (this.recentIncreaseDic != null && this.recentIncreaseDic.Count > 0)
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    foreach (long k in this.recentIncreaseDic.Keys)
                    {
                        sqls.Add("UPDATE HIS_EXP_MEST_MATY_REQ SET DD_AMOUNT = NVL(DD_AMOUNT, 0) - :" + SqlBind.AddP(sqlParams, this.recentIncreaseDic[k]) + " WHERE ID = :" + SqlBind.AddP(sqlParams, k));
                    }
                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        LogSystem.Warn("Tang rollback so luong DD_AMOUNT that bai. Sql:" + string.Join("; ", sqls));
                    }
                    this.recentIncreaseDic = null; //tranh truong hop goi rollback 2 lan
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
