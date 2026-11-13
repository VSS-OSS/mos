using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisMaterialBean;
using MOS.MANAGER.HisMaterialBean.Handle;
using MOS.MANAGER.HisMaterialBean.Update;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisExpMest.Aggr.Export
{
    partial class MaterialProcessor : BusinessBase
    {
        internal MaterialProcessor()
            : base()
        {
        }

        internal MaterialProcessor(CommonParam paramUpdate)
            : base(paramUpdate)
        {
        }


        internal bool Run(HIS_EXP_MEST aggrExpMest, ref List<HIS_EXP_MEST_MATERIAL> hisExpMestMaterials, string loginName, string userName, long? expTime, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            try
            {
                this.ProcessExpMestMaterial(aggrExpMest.ID, ref hisExpMestMaterials, loginName, userName, expTime, ref sqls, sqlParams);
                this.ProcessMaterialBean(hisExpMestMaterials, aggrExpMest.MEDI_STOCK_ID, ref sqls, sqlParams);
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
                sqls.Add(new HisMaterialBeanExport(param).GenSql(expMestMaterialIds, mediStockId, sqlParams));
            }
        }

        /// <summary>
        /// Bo sung thong tin xuat vao exp_mest_material
        /// </summary>
        /// <param name="expMestMaterials"></param>
        /// <param name="loginName"></param>
        /// <param name="userName"></param>
        /// <param name="expTime"></param>
        private void ProcessExpMestMaterial(long aggrExpMestId, ref List<HIS_EXP_MEST_MATERIAL> expMestMaterials, string loginName, string userName, long? expTime, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            //Lay cac du lieu chua duoc xuat va da duoc duyet
            HisExpMestMaterialFilterQuery filter = new HisExpMestMaterialFilterQuery();
            filter.TDL_AGGR_EXP_MEST_ID__OR__EXP_MEST_ID = aggrExpMestId;
            filter.IS_EXPORT = false;
            filter.IS_APPROVED = true;

            expMestMaterials = new HisExpMestMaterialGet().Get(filter);

            if (IsNotNullOrEmpty(expMestMaterials))
            {
                List<long> expMestMaterialIds = expMestMaterials.Select(o => o.ID).ToList();

                //Bind toan bo gia tri (ke ca IN-list ID); thu tu AddP = thu tu xuat hien trong text
                string sql = "UPDATE HIS_EXP_MEST_MATERIAL SET IS_EXPORT = " + MOS.UTILITY.Constant.IS_TRUE
                    + ", EXP_LOGINNAME = :" + SqlBind.AddP(sqlParams, loginName)
                    + ", EXP_USERNAME = :" + SqlBind.AddP(sqlParams, userName)
                    + ", EXP_TIME = :" + SqlBind.AddP(sqlParams, expTime)
                    + " WHERE " + SqlBind.AddIn(sqlParams, "ID", expMestMaterialIds);

                sqls.Add(sql);
            }
        }
    }
}
