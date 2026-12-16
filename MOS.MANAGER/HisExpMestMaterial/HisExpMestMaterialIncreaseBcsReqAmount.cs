using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMestMaterial
{
    class HisExpMestMaterialIncreaseBcsReqAmount : BusinessBase
    {
        Dictionary<long, decimal> dicIncrease;
        internal HisExpMestMaterialIncreaseBcsReqAmount()
            : base()
        {

        }

        internal HisExpMestMaterialIncreaseBcsReqAmount(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(Dictionary<long, decimal> dicData)
        {
            bool result = false;
            try
            {
                if (dicData != null && dicData.Count > 0)
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    foreach (var dic in dicData)
                    {
                        sqls.Add("UPDATE HIS_EXP_MEST_MATERIAL SET BCS_REQ_AMOUNT = NVL(BCS_REQ_AMOUNT,0) + :" + SqlBind.AddP(sqlParams, dic.Value) + " WHERE ID = :" + SqlBind.AddP(sqlParams, dic.Key));
                    }
                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        LogSystem.Warn("Tang so luong BCS_REQ_AMOUNT that bai. Sql:" + string.Join("; ", sqls));
                        return false;
                    }
                    result = true;
                    this.dicIncrease = dicData;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal void RollbackData()
        {
            if (this.dicIncrease != null && this.dicIncrease.Count > 0)
            {
                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                foreach (var dic in dicIncrease)
                {
                    sqls.Add("UPDATE HIS_EXP_MEST_MATERIAL SET BCS_REQ_AMOUNT = NVL(BCS_REQ_AMOUNT,0) - :" + SqlBind.AddP(sqlParams, dic.Value) + " WHERE ID = :" + SqlBind.AddP(sqlParams, dic.Key));
                }
                if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    LogSystem.Warn("Rollback tang so luong TH_AMOUNT that bai. Sql:" + string.Join("; ", sqls));
                }
                this.dicIncrease = null; //tranh truong hop goi rollback 2 lan
            }
        }
    }
}
