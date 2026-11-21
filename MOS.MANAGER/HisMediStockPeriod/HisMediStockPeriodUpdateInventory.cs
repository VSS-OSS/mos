using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisMestPeriodMate;
using MOS.MANAGER.HisMestPeriodMedi;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMediStockPeriod
{
    class HisMediStockPeriodUpdateInventory : BusinessBase
    {
        private HisMestPeriodMediUpdate hisMestPeriodMediUpdate;

        private void Init()
        {
            this.hisMestPeriodMediUpdate = new HisMestPeriodMediUpdate(param);
            this.hisMestPeriodMediUpdate = new HisMestPeriodMediUpdate(param);
        }

        internal HisMediStockPeriodUpdateInventory()
            : base()
        {
            this.Init();
        }

        internal HisMediStockPeriodUpdateInventory(CommonParam paramUpdate)
            : base(paramUpdate)
        {
            this.Init();
        }

        internal bool Run(HisMediStockPeriodInventorySDO sdo)
        {
            bool result = false;
            try
            {
                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                GenSql(sdo.MediStockPeriodId, sdo.Materials, ref sqls, ref sqlParams);
                GenSql(sdo.MediStockPeriodId, sdo.Medicines, ref sqls, ref sqlParams);
                if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    LogSystem.Warn("Cap nhat so luong kiem ke that bai");
                }
                else
                {
                    result = true;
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

        private void GenSql(long mediStockPeriodId, List<HisMestPeriodMateSDO> materials, ref List<string> sqls)
        {
            if (IsNotNullOrEmpty(materials))
            {
                foreach (HisMestPeriodMateSDO sdo in materials)
                {
                    string sql = string.Format(System.Globalization.CultureInfo.InvariantCulture, "UPDATE HIS_MEST_PERIOD_MATE S SET S.INVENTORY_AMOUNT = {0} WHERE S.ID = {1} AND S.MEDI_STOCK_PERIOD_ID = {2}", sdo.InventoryAmount, sdo.Id, mediStockPeriodId);
                    sqls.Add(sql);
                }
            }
        }

        private void GenSql(long mediStockPeriodId, List<HisMestPeriodMediSDO> materials, ref List<string> sqls)
        {
            if (IsNotNullOrEmpty(materials))
            {
                foreach (HisMestPeriodMediSDO sdo in materials)
                {
                    string sql = string.Format(System.Globalization.CultureInfo.InvariantCulture,"UPDATE HIS_MEST_PERIOD_MEDI S SET S.INVENTORY_AMOUNT = {0} WHERE S.ID = {1} AND S.MEDI_STOCK_PERIOD_ID = {2}", sdo.InventoryAmount, sdo.Id, mediStockPeriodId);
                    sqls.Add(sql);

                }
            }
        }
        private void GenSql(long mediStockPeriodId, List<HisMestPeriodMateSDO> materials, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            if (!IsNotNullOrEmpty(materials))
            {
                return;
            }
            foreach (HisMestPeriodMateSDO material in materials)
            {
                string item = "UPDATE HIS_MEST_PERIOD_MATE S SET S.INVENTORY_AMOUNT = :" + SqlBind.AddP(sqlParams, material.InventoryAmount) + " WHERE S.ID = :" + SqlBind.AddP(sqlParams, material.Id) + " AND S.MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(sqlParams, mediStockPeriodId);
                sqls.Add(item);
            }
        }

        private void GenSql(long mediStockPeriodId, List<HisMestPeriodMediSDO> materials, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            if (!IsNotNullOrEmpty(materials))
            {
                return;
            }
            foreach (HisMestPeriodMediSDO material in materials)
            {
                string item = "UPDATE HIS_MEST_PERIOD_MEDI S SET S.INVENTORY_AMOUNT = :" + SqlBind.AddP(sqlParams, material.InventoryAmount) + " WHERE S.ID = :" + SqlBind.AddP(sqlParams, material.Id) + " AND S.MEDI_STOCK_PERIOD_ID = :" + SqlBind.AddP(sqlParams, mediStockPeriodId);
                sqls.Add(item);
            }
        }

    }
}
