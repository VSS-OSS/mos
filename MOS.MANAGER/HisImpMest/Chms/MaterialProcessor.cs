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
using Inventec.Common.Logging;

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

        internal bool Run(HIS_IMP_MEST impMest, List<HIS_EXP_MEST_MATERIAL> hisExpMestMaterials, ref List<HIS_IMP_MEST_MATERIAL> hisImpMestMaterials, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (IsNotNullOrEmpty(hisExpMestMaterials))
                {
                    List<HIS_IMP_MEST_MATERIAL> list = new List<HIS_IMP_MEST_MATERIAL>();
                    var list2 = (from g in hisExpMestMaterials
                        group g by new { g.MATERIAL_ID, g.SERIAL_NUMBER }).ToList();
                    foreach (var item3 in list2)
                    {
                        decimal num = item3.Sum((HIS_EXP_MEST_MATERIAL s) => s.AMOUNT);
                        if (!(num <= 0m))
                        {
                            List<HIS_EXP_MEST_MATERIAL> list3 = item3.Where((HIS_EXP_MEST_MATERIAL m) => m.REMAIN_REUSE_COUNT.HasValue).ToList();
                            long? rEMAIN_REUSE_COUNT = (IsNotNullOrEmpty(list3) ? list3.Min((HIS_EXP_MEST_MATERIAL m) => m.REMAIN_REUSE_COUNT) : ((long?)null));
                            HIS_IMP_MEST_MATERIAL hIS_IMP_MEST_MATERIAL = new HIS_IMP_MEST_MATERIAL();
                            hIS_IMP_MEST_MATERIAL.MATERIAL_ID = item3.Key.MATERIAL_ID.GetValueOrDefault();
                            hIS_IMP_MEST_MATERIAL.IMP_MEST_ID = impMest.ID;
                            hIS_IMP_MEST_MATERIAL.AMOUNT = num;
                            hIS_IMP_MEST_MATERIAL.SERIAL_NUMBER = item3.Key.SERIAL_NUMBER;
                            hIS_IMP_MEST_MATERIAL.REMAIN_REUSE_COUNT = rEMAIN_REUSE_COUNT;
                            list.Add(hIS_IMP_MEST_MATERIAL);
                        }
                    }
                    if (IsNotNullOrEmpty(list))
                    {
                        if (!hisImpMestMaterialCreate.CreateList(list))
                        {
                            throw new Exception("Tao HIS_EXP_MEST_MATERIAL that bai");
                        }
                        Mapper.CreateMap<HIS_EXP_MEST_MATERIAL, HIS_EXP_MEST_MATERIAL>();
                        foreach (HIS_IMP_MEST_MATERIAL item in list)
                        {
                            List<HIS_EXP_MEST_MATERIAL> list4 = hisExpMestMaterials.Where((HIS_EXP_MEST_MATERIAL o) => o.MATERIAL_ID == item.MATERIAL_ID && o.SERIAL_NUMBER == item.SERIAL_NUMBER).ToList();
                            list4.ForEach(delegate(HIS_EXP_MEST_MATERIAL o)
                            {
                                o.CK_IMP_MEST_MATERIAL_ID = item.ID;
                            });
                            string item2 = DAOWorker.SqlDAO.AddInClause(list4.Select((HIS_EXP_MEST_MATERIAL s) => s.ID).ToList(), "UPDATE HIS_EXP_MEST_MATERIAL SET CK_IMP_MEST_MATERIAL_ID = :" + SqlBind.AddP(sqlParams, item.ID) + " WHERE %IN_CLAUSE%", "ID");
                            sqls.Add(item2);
                        }
                        hisImpMestMaterials = list;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                return false;
            }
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
