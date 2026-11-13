using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisMedicineBean.Handle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.InPres.Export
{
    class MedicineProcessor : BusinessBase
    {
        internal MedicineProcessor()
            : base()
        {
        }

        internal MedicineProcessor(CommonParam paramUpdate)
            : base(paramUpdate)
        {
        }


        internal bool Run(HIS_EXP_MEST expMest, ref List<HIS_EXP_MEST_MEDICINE> hisExpMestMedicines, string loginName, string userName, long? expTime, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            try
            {
                this.ProcessExpMestMedicine(expMest.ID, ref hisExpMestMedicines, loginName, userName, expTime, ref sqls, sqlParams);
                this.ProcessMedicineBean(hisExpMestMedicines,expMest.MEDI_STOCK_ID, ref sqls, sqlParams);
                return true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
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
                sqls.Add(new HisMedicineBeanExport(param).GenSql(expMestMedicineIds, mediStockId, sqlParams));
            }
        }

        /// <summary>
        /// Bo sung thong tin xuat vao exp_mest_medicine
        /// </summary>
        /// <param name="expMestMedicines"></param>
        /// <param name="loginName"></param>
        /// <param name="userName"></param>
        /// <param name="expTime"></param>
        private void ProcessExpMestMedicine(long expMestId, ref List<HIS_EXP_MEST_MEDICINE> expMestMedicines, string loginName, string userName, long? expTime, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            //Lay cac du lieu chua duoc xuat va da duoc duyet
            HisExpMestMedicineFilterQuery filter = new HisExpMestMedicineFilterQuery();
            filter.EXP_MEST_ID = expMestId;
            filter.IS_EXPORT = false;
            filter.IS_APPROVED = true;

            expMestMedicines = new HisExpMestMedicineGet().Get(filter);

            if (IsNotNullOrEmpty(expMestMedicines))
            {
                List<long> expMestMedicineIds = expMestMedicines.Select(o => o.ID).ToList();

                //Bind toan bo gia tri (ke ca IN-list ID); thu tu AddP = thu tu xuat hien trong text
                string sql = "UPDATE HIS_EXP_MEST_MEDICINE SET IS_EXPORT = " + MOS.UTILITY.Constant.IS_TRUE
                    + ", EXP_LOGINNAME = :" + SqlBind.AddP(sqlParams, loginName)
                    + ", EXP_USERNAME = :" + SqlBind.AddP(sqlParams, userName)
                    + ", EXP_TIME = :" + SqlBind.AddP(sqlParams, expTime)
                    + " WHERE " + SqlBind.AddIn(sqlParams, "ID", expMestMedicineIds);

                sqls.Add(sql);
            }
        }
    }
}
