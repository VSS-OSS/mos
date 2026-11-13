using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisMedicineBean;
using MOS.MANAGER.HisMedicineBean.Handle;
using MOS.MANAGER.HisMedicineBean.Update;
using MOS.MANAGER.HisMediStockMety;
using MOS.UTILITY;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisExpMest.Common.Export
{
    partial class MedicineProcessor : BusinessBase
    {
        private HisMedicineBeanExport hisMedicineBeanExport;

        internal MedicineProcessor()
            : base()
        {
            this.Init();
        }

        internal MedicineProcessor(CommonParam paramUpdate)
            : base(paramUpdate)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisMedicineBeanExport = new HisMedicineBeanExport(param);
        }

        internal bool Run(List<HIS_EXP_MEST_MEDICINE> hisExpMestMedicines, long mediStockId, string loginName, string userName, long? expTime, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            try
            {
                this.ProcessMedicineBean(hisExpMestMedicines, mediStockId, ref sqls, sqlParams);

                this.ProcessExpMestMedicine(hisExpMestMedicines, loginName, userName, expTime, ref sqls, sqlParams);
                
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Cap nhat his_medicine_bean
        /// </summary>
        /// <param name="hisExpMestMedicines"></param>
        private void ProcessMedicineBean(List<HIS_EXP_MEST_MEDICINE> hisExpMestMedicines, long mediStockId, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            if (IsNotNullOrEmpty(hisExpMestMedicines))
            {
                List<long> expMestMedicineIds = hisExpMestMedicines.Select(o => o.ID).ToList();
                sqls.Add(this.hisMedicineBeanExport.GenSql(expMestMedicineIds, mediStockId, sqlParams));
            }
        }

        private void ProcessExpMestMedicine(List<HIS_EXP_MEST_MEDICINE> hisExpMestMedicines, string loginName, string userName, long? expTime, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            if (IsNotNullOrEmpty(hisExpMestMedicines))
            {
                //Bind toan bo gia tri (ke ca IN-list ID); thu tu AddP = thu tu xuat hien trong text
                string sql = "UPDATE HIS_EXP_MEST_MEDICINE SET IS_EXPORT = 1"
                    + ", EXP_LOGINNAME = :" + SqlBind.AddP(sqlParams, loginName ?? "")
                    + ", EXP_USERNAME = :" + SqlBind.AddP(sqlParams, userName ?? "")
                    + ", EXP_TIME = :" + SqlBind.AddP(sqlParams, expTime)
                    + " WHERE " + SqlBind.AddIn(sqlParams, "ID", hisExpMestMedicines.Select(s => s.ID).ToList());

                sqls.Add(sql);
            }
        }
    }
}
