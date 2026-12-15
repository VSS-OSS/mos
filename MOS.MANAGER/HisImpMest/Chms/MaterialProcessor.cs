using AutoMapper;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisImpMestMaterial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisImpMest.Chms
{
    class MaterialProcessor : BusinessBase
    {
        private HisImpMestMaterialCreate hisImpMestMaterialCreate;
        //private HisExpMestMaterialUpdate hisExpMestMaterialUpdate;

        internal MaterialProcessor(CommonParam param)
            : base(param)
        {
            //this.hisExpMestMaterialUpdate = new HisExpMestMaterialUpdate(param);
            this.hisImpMestMaterialCreate = new HisImpMestMaterialCreate(param);
        }

        /// <summary>
        /// Bind ID vao sqlParams (ben goi Execute(sqls, sqlParams)).
        /// </summary>
        internal bool Run(HIS_IMP_MEST impMest, List<HIS_EXP_MEST_MATERIAL> hisExpMestMaterials, ref List<HIS_IMP_MEST_MATERIAL> hisImpMestMaterials, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool result = false;
            try
            {
                if (IsNotNullOrEmpty(hisExpMestMaterials))
                {
                    List<HIS_IMP_MEST_MATERIAL> impMestMaterials = new List<HIS_IMP_MEST_MATERIAL>();

                    var Groups = hisExpMestMaterials.GroupBy(g => new { g.MATERIAL_ID, g.SERIAL_NUMBER}).ToList();
                    foreach (var group in Groups)
                    {
                        decimal amount = group.Sum(s => s.AMOUNT);
                        if (amount <= 0)
                            continue;
                        var reCount = group.Where(m => m.REMAIN_REUSE_COUNT.HasValue).ToList();
                        long? remainReuseCount = IsNotNullOrEmpty(reCount) ? reCount.Min(m => m.REMAIN_REUSE_COUNT) : null;
                        HIS_IMP_MEST_MATERIAL impMaterial = new HIS_IMP_MEST_MATERIAL();
                        impMaterial.MATERIAL_ID = group.Key.MATERIAL_ID ?? 0;
                        impMaterial.IMP_MEST_ID = impMest.ID;
                        impMaterial.AMOUNT = amount;
                        impMaterial.SERIAL_NUMBER = group.Key.SERIAL_NUMBER;
                        impMaterial.REMAIN_REUSE_COUNT = remainReuseCount;
                        impMestMaterials.Add(impMaterial);
                    }
                    if (IsNotNullOrEmpty(impMestMaterials))
                    {
                        if (!this.hisImpMestMaterialCreate.CreateList(impMestMaterials))
                        {
                            throw new Exception("Tao HIS_EXP_MEST_MATERIAL that bai");
                        }
                        Mapper.CreateMap<HIS_EXP_MEST_MATERIAL, HIS_EXP_MEST_MATERIAL>();

                        foreach (var item in impMestMaterials)
                        {
                            List<HIS_EXP_MEST_MATERIAL> listGroup = hisExpMestMaterials.Where(o => o.MATERIAL_ID == item.MATERIAL_ID && o.SERIAL_NUMBER == item.SERIAL_NUMBER).ToList();
                            listGroup.ForEach(o => o.CK_IMP_MEST_MATERIAL_ID = item.ID);

                            string sql = "UPDATE HIS_EXP_MEST_MATERIAL SET CK_IMP_MEST_MATERIAL_ID = :" + SqlBind.AddP(sqlParams, item.ID) + " WHERE " + SqlBind.AddIn(sqlParams, "ID", listGroup.Select(s => s.ID).ToList());
                            sqls.Add(sql);
                        }
                        hisImpMestMaterials = impMestMaterials;
                    }
                }
                result = true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal void Rollback()
        {
            try
            {
                //this.hisExpMestMaterialUpdate.RollbackData();
                this.hisImpMestMaterialCreate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
