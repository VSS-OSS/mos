using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMest;
using MOS.MANAGER.HisImpMest;
using MOS.MANAGER.HisMestPeriodMate;
using MOS.MANAGER.HisMestPeriodMaty;
using MOS.MANAGER.HisMestPeriodMedi;
using MOS.MANAGER.HisMestPeriodMety;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMediStockPeriod
{
    class HisMediStockPeriodTruncate : BusinessBase
    {
        internal HisMediStockPeriodTruncate()
            : base()
        {

        }

        internal HisMediStockPeriodTruncate(CommonParam paramTruncate)
            : base(paramTruncate)
        {

        }

        internal bool Truncate(long id)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_MEDI_STOCK_PERIOD raw = null;
                HisMediStockPeriodCheck checker = new HisMediStockPeriodCheck(param);
                valid = valid && checker.CheckConstraint(id);
                valid = valid && checker.VerifyId(id, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.IsNotApprove(raw);
                if (valid)
                {
                    //Thu tu AddP = thu tu cau trong list sqls ben duoi
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    string deleteMestPeriodMedi = "DELETE FROM HIS_MEST_PERIOD_MEDI WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(sqlParams, id);
                    string deleteMestPeriodMate = "DELETE FROM HIS_MEST_PERIOD_MATE WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(sqlParams, id);
                    string deleteMestPeriodMety = "DELETE FROM HIS_MEST_PERIOD_METY WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(sqlParams, id);
                    string deleteMestPeriodMaty = "DELETE FROM HIS_MEST_PERIOD_MATY WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(sqlParams, id);
                    string deleteMestPeriodBlty = "DELETE FROM HIS_MEST_PERIOD_BLTY WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(sqlParams, id);
                    string deleteMestPeriodBlood = "DELETE FROM HIS_MEST_PERIOD_BLOOD WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(sqlParams, id);
                    string deleteMestInveUser = "DELETE FROM HIS_MEST_INVE_USER U WHERE EXISTS (SELECT 1 FROM HIS_MEST_INVENTORY M WHERE U.MEST_INVENTORY_ID = M.ID AND M.MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(sqlParams, id) + ")";
                    string deleteInventory = "DELETE FROM HIS_MEST_INVENTORY WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(sqlParams, id);
                    string resetExpMestMedicine = "UPDATE HIS_EXP_MEST_MEDICINE SET MEDI_STOCK_PERIOD_ID = NULL WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(sqlParams, id);
                    string resetExpMestBlood = "UPDATE HIS_EXP_MEST_BLOOD SET MEDI_STOCK_PERIOD_ID = NULL WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(sqlParams, id);
                    string resetExpMestMaterial = "UPDATE HIS_EXP_MEST_MATERIAL SET MEDI_STOCK_PERIOD_ID = NULL WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(sqlParams, id);
                    string resetImpMest = "UPDATE HIS_IMP_MEST SET MEDI_STOCK_PERIOD_ID = NULL WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(sqlParams, id);
                    string deleteMediStockPeriod = "DELETE HIS_MEDI_STOCK_PERIOD WHERE ID = :" + SqlBind.AddP(sqlParams, id);

                    List<string> sqls = new List<string>() {
                        deleteMestPeriodMedi,
                        deleteMestPeriodMate,
                        deleteMestPeriodMety,
                        deleteMestPeriodMaty,
                        deleteMestPeriodBlty,
                        deleteMestPeriodBlood,
                        deleteMestInveUser,
                        deleteInventory,
                        resetExpMestMedicine,
                        resetExpMestBlood,
                        resetExpMestMaterial,
                        resetImpMest,
                        deleteMediStockPeriod
                    };
                    result = DAOWorker.SqlDAO.Execute(sqls, sqlParams);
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
    }
}
