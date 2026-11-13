using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisMaterialBean;
using MOS.MANAGER.HisMaterialBean.Handle;
using MOS.MANAGER.HisMaterialBean.Update;
using MOS.MANAGER.HisMediStockMaty;
using MOS.UTILITY;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisExpMest.Common.Export
{
    partial class MaterialProcessor : BusinessBase
    {
        private HisMaterialBeanExport hisMaterialBeanExport;

        internal MaterialProcessor()
            : base()
        {
            this.Init();
        }

        internal MaterialProcessor(CommonParam paramUpdate)
            : base(paramUpdate)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisMaterialBeanExport = new HisMaterialBeanExport(param);
        }

        internal bool Run(List<HIS_EXP_MEST_MATERIAL> hisExpMestMaterials, long mediStockId, string loginName, string userName, long? expTime, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            try
            {
                this.ProcessMaterialBean(hisExpMestMaterials, mediStockId, ref sqls, sqlParams);
                this.ProcessExpMestMaterial(hisExpMestMaterials, loginName, userName, expTime, ref sqls, sqlParams);
                
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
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
