using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMestMedicine
{
    class HisExpMestMedicineDecreaseBcsReqAmount : BusinessBase
    {
        Dictionary<long, decimal> dicDecrease;
        internal HisExpMestMedicineDecreaseBcsReqAmount()
            : base()
        {

        }

        internal HisExpMestMedicineDecreaseBcsReqAmount(CommonParam param)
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
                        sqls.Add("UPDATE HIS_EXP_MEST_MEDICINE SET BCS_REQ_AMOUNT = NVL(BCS_REQ_AMOUNT,0) - :" + SqlBind.AddP(sqlParams, dic.Value) + " WHERE ID = :" + SqlBind.AddP(sqlParams, dic.Key));
                    }
                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        LogSystem.Warn("giam so luong BCS_REQ_AMOUNT that bai. Sql:" + string.Join("; ", sqls));
                        return false;
                    }
                    result = true;
                    this.dicDecrease = dicData;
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
            if (this.dicDecrease != null && this.dicDecrease.Count > 0)
            {
                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                foreach (var dic in dicDecrease)
                {
                    sqls.Add("UPDATE HIS_EXP_MEST_MEDICINE SET BCS_REQ_AMOUNT = NVL(BCS_REQ_AMOUNT,0) + :" + SqlBind.AddP(sqlParams, dic.Value) + " WHERE ID = :" + SqlBind.AddP(sqlParams, dic.Key));
                }
                if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    LogSystem.Warn("Rollback giam so luong BCS_REQ_AMOUNT that bai. Sql:" + string.Join("; ", sqls));
                }
                this.dicDecrease = null; //tranh truong hop goi rollback 2 lan
            }
        }
    }
}
