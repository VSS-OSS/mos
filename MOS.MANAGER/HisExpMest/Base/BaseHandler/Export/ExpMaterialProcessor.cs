using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisMaterialBean.Handle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.Base.BaseHandler.Export
{
    class ExpMaterialProcessor : BusinessBase
    {
        private HisMaterialBeanExport hisMaterialBeanExport;

        internal ExpMaterialProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisMaterialBeanExport = new HisMaterialBeanExport(param);
        }

        internal bool Run(HIS_EXP_MEST expMest, List<HIS_EXP_MEST_MATERIAL> expMestMaterials, string loginname, string username, long expTime, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            bool result = false;
            try
            {
                if (IsNotNullOrEmpty(expMestMaterials))
                {
                    this.ProcessMaterialBean(expMestMaterials, expMest.MEDI_STOCK_ID, ref sqls, sqlParams);
                    this.ProcessExpMestMaterial(expMestMaterials, loginname, username, expTime, ref sqls, sqlParams);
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
        /// Cap nhat his_material_bean
        /// </summary>
        /// <param name="hisExpMestMaterials"></param>
        private void ProcessMaterialBean(List<HIS_EXP_MEST_MATERIAL> hisExpMestMaterials, long mediStockId, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            if (IsNotNullOrEmpty(hisExpMestMaterials))
            {
                List<long> expMestMaterialIds = hisExpMestMaterials.Select(o => o.ID).ToList();
                sqls.Add(this.hisMaterialBeanExport.GenSql(expMestMaterialIds, mediStockId, sqlParams));
            }
        }

        private void ProcessExpMestMaterial(List<HIS_EXP_MEST_MATERIAL> hisExpMestMaterials, string loginName, string userName, long? expTime, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            if (IsNotNullOrEmpty(hisExpMestMaterials))
            {
                //Bind toan bo gia tri (ke ca IN-list ID); thu tu AddP = thu tu xuat hien trong text
                string sql = "UPDATE HIS_EXP_MEST_MATERIAL SET IS_EXPORT = 1"
                    + ", EXP_LOGINNAME = :" + SqlBind.AddP(sqlParams, loginName ?? "")
                    + ", EXP_USERNAME = :" + SqlBind.AddP(sqlParams, userName ?? "")
                    + ", EXP_TIME = :" + SqlBind.AddP(sqlParams, expTime)
                    + " WHERE " + SqlBind.AddIn(sqlParams, "ID", hisExpMestMaterials.Select(s => s.ID).ToList());

                sqls.Add(sql);
            }
        }
    }
}
