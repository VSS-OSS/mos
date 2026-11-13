using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisMedicineBean.Handle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.Base.BaseHandler.Export
{
    class ExpMedicineProcessor : BusinessBase
    {
        private HisMedicineBeanExport hisMedicineBeanExport;

        internal ExpMedicineProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisMedicineBeanExport = new HisMedicineBeanExport(param);
        }

        internal bool Run(HIS_EXP_MEST expMest, List<HIS_EXP_MEST_MEDICINE> expMestMedicines, string loginname, string username, long expTime, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            bool result = false;
            try
            {
                if (IsNotNullOrEmpty(expMestMedicines))
                {
                    this.ProcessMedicineBean(expMestMedicines, expMest.MEDI_STOCK_ID, ref sqls, sqlParams);
                    this.ProcessExpMestMedicine(expMestMedicines, loginname, username, expTime, ref sqls, sqlParams);
                }
                result = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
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
