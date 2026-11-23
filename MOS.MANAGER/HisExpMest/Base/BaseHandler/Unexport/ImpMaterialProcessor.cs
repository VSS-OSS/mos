using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisImpMest;
using MOS.MANAGER.HisMaterialBean.Handle;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisExpMest.Base.BaseHandler.Unexport
{
    class ImpMaterialProcessor : BusinessBase
    {
        private HisMaterialBeanSplit hisMaterialBeanSplit;
        private HisMaterialBeanUnimport hisMaterialBeanUnimport;

        internal ImpMaterialProcessor(CommonParam param)
            : base(param)
        {
            this.hisMaterialBeanSplit = new HisMaterialBeanSplit(param);
            this.hisMaterialBeanUnimport = new HisMaterialBeanUnimport(param);
        }

        internal bool Run(HIS_IMP_MEST impMest, List<HIS_IMP_MEST_MATERIAL> impMaterials, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (IsNotNullOrEmpty(impMaterials))
                {
                    HisImpMestCheck hisImpMestCheck = new HisImpMestCheck(base.param);
                    List<ExpMaterialSDO> list = new List<ExpMaterialSDO>();
                    List<IGrouping<long, HIS_IMP_MEST_MATERIAL>> list2 = (from g in impMaterials
                        group g by g.MATERIAL_ID).ToList();
                    foreach (IGrouping<long, HIS_IMP_MEST_MATERIAL> item2 in list2)
                    {
                        if (!hisImpMestCheck.CheckCorrectImpExpMaterial(item2.Key, impMest.MEDI_STOCK_ID, impMest.ID))
                        {
                            MessageUtil.SetMessage(base.param, Message.Enum.HisImpMest_ThuocVatTuDaDuocXuat);
                            throw new Exception("Du lieu nhap, xuat khong con tinh dung dan khi huy nhap. MaterialId: " + item2.Key);
                        }
                        decimal num = item2.Sum((HIS_IMP_MEST_MATERIAL s) => s.AMOUNT);
                        if (!(num <= 0m))
                        {
                            ExpMaterialSDO expMaterialSDO = new ExpMaterialSDO();
                            expMaterialSDO.Amount = num;
                            expMaterialSDO.MaterialId = item2.Key;
                            list.Add(expMaterialSDO);
                        }
                    }
                    List<HIS_MATERIAL_BEAN> listToUse = null;
                    if (!hisMaterialBeanSplit.SplitByMaterial(list, impMest.MEDI_STOCK_ID, ref listToUse))
                    {
                        MessageUtil.SetMessage(base.param, Message.Enum.HisImpMest_ThuocVatTuDaDuocXuat);
                        throw new Exception("Khong tach du bean theo medicine, co the do khong du so luong " + LogUtil.TraceData("medicineSDOs", list));
                    }
                    if (!hisMaterialBeanUnimport.Run(listToUse.Select((HIS_MATERIAL_BEAN s) => s.ID).ToList(), impMest.MEDI_STOCK_ID))
                    {
                        throw new Exception("Update IS_ACTIVE, MEDI_STOCK_ID cho MATERIAL_BEAN that bai");
                    }
                    string item = DAOWorker.SqlDAO.AddInClause(impMaterials.Select((HIS_IMP_MEST_MATERIAL s) => s.ID).ToList(), "UPDATE HIS_EXP_MEST_MATERIAL SET CK_IMP_MEST_MATERIAL_ID = NULL WHERE %IN_CLAUSE% ", "CK_IMP_MEST_MATERIAL_ID");
                    sqls.Add(item);
                    sqls.Add("DELETE HIS_IMP_MEST_MATERIAL WHERE IMP_MEST_ID = :" + SqlBind.AddP(sqlParams, impMest.ID));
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
                this.hisMaterialBeanUnimport.Rollback();
                this.hisMaterialBeanSplit.RollBack();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
