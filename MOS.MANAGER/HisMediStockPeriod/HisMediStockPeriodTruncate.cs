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
                bool flag = true;
                HIS_MEDI_STOCK_PERIOD data = null;
                HisMediStockPeriodCheck hisMediStockPeriodCheck = new HisMediStockPeriodCheck(base.param);
                if (flag && hisMediStockPeriodCheck.CheckConstraint(id) && hisMediStockPeriodCheck.VerifyId(id, ref data) && hisMediStockPeriodCheck.IsUnLock(data) && hisMediStockPeriodCheck.IsNotApprove(data))
                {
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    string item = "DELETE FROM HIS_MEST_PERIOD_MEDI WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(dictionary, id);
                    string item2 = "DELETE FROM HIS_MEST_PERIOD_MATE WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(dictionary, id);
                    string item3 = "DELETE FROM HIS_MEST_PERIOD_METY WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(dictionary, id);
                    string item4 = "DELETE FROM HIS_MEST_PERIOD_MATY WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(dictionary, id);
                    string item5 = "DELETE FROM HIS_MEST_PERIOD_BLTY WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(dictionary, id);
                    string item6 = "DELETE FROM HIS_MEST_PERIOD_BLOOD WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(dictionary, id);
                    string item7 = "DELETE FROM HIS_MEST_INVE_USER U WHERE EXISTS (SELECT 1 FROM HIS_MEST_INVENTORY M WHERE U.MEST_INVENTORY_ID = M.ID AND M.MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(dictionary, id) + ")";
                    string item8 = "DELETE FROM HIS_MEST_INVENTORY WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(dictionary, id);
                    string item9 = "UPDATE HIS_EXP_MEST_MEDICINE SET MEDI_STOCK_PERIOD_ID = NULL WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(dictionary, id);
                    string item10 = "UPDATE HIS_EXP_MEST_BLOOD SET MEDI_STOCK_PERIOD_ID = NULL WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(dictionary, id);
                    string item11 = "UPDATE HIS_EXP_MEST_MATERIAL SET MEDI_STOCK_PERIOD_ID = NULL WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(dictionary, id);
                    string item12 = "UPDATE HIS_IMP_MEST SET MEDI_STOCK_PERIOD_ID = NULL WHERE MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(dictionary, id);
                    string item13 = "DELETE HIS_MEDI_STOCK_PERIOD WHERE ID = :" + SqlBind.AddP(dictionary, id);
                    List<string> sqls = new List<string>
                    {
                        item, item2, item3, item4, item5, item6, item7, item8, item9, item10,
                        item11, item12, item13
                    };
                    result = DAOWorker.SqlDAO.Execute(sqls, dictionary);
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
    }
}
