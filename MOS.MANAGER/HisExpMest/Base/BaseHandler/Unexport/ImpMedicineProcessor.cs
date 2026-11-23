using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisImpMest;
using MOS.MANAGER.HisMedicineBean.Handle;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisExpMest.Base.BaseHandler.Unexport
{
    class ImpMedicineProcessor : BusinessBase
    {
        private HisMedicineBeanSplit hisMedicineBeanSplit;
        private HisMedicineBeanUnimport hisMedicineBeanUnimport;

        internal ImpMedicineProcessor(CommonParam param)
            : base(param)
        {
            this.hisMedicineBeanSplit = new HisMedicineBeanSplit(param);
            this.hisMedicineBeanUnimport = new HisMedicineBeanUnimport(param);
        }

        internal bool Run(HIS_IMP_MEST impMest, List<HIS_IMP_MEST_MEDICINE> impMedicines, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (IsNotNullOrEmpty(impMedicines))
                {
                    HisImpMestCheck hisImpMestCheck = new HisImpMestCheck(base.param);
                    List<ExpMedicineSDO> list = new List<ExpMedicineSDO>();
                    List<IGrouping<long, HIS_IMP_MEST_MEDICINE>> list2 = (from g in impMedicines
                        group g by g.MEDICINE_ID).ToList();
                    foreach (IGrouping<long, HIS_IMP_MEST_MEDICINE> item2 in list2)
                    {
                        if (!hisImpMestCheck.CheckCorrectImpExpMedicine(item2.Key, impMest.MEDI_STOCK_ID, impMest.ID))
                        {
                            MessageUtil.SetMessage(base.param, Message.Enum.HisImpMest_ThuocVatTuDaDuocXuat);
                            throw new Exception("Du lieu nhap, xuat khong con tinh dung dan khi huy nhap. MedicineId: " + item2.Key);
                        }
                        decimal num = item2.Sum((HIS_IMP_MEST_MEDICINE s) => s.AMOUNT);
                        if (!(num <= 0m))
                        {
                            ExpMedicineSDO expMedicineSDO = new ExpMedicineSDO();
                            expMedicineSDO.Amount = num;
                            expMedicineSDO.MedicineId = item2.Key;
                            list.Add(expMedicineSDO);
                        }
                    }
                    List<HIS_MEDICINE_BEAN> listToUse = null;
                    if (!hisMedicineBeanSplit.SplitByMedicine(list, impMest.MEDI_STOCK_ID, ref listToUse))
                    {
                        MessageUtil.SetMessage(base.param, Message.Enum.HisImpMest_ThuocVatTuDaDuocXuat);
                        throw new Exception("Khong tach du bean theo medicine, co the do khong du so luong " + LogUtil.TraceData("medicineSDOs", list));
                    }
                    if (!hisMedicineBeanUnimport.Run(listToUse.Select((HIS_MEDICINE_BEAN s) => s.ID).ToList(), impMest.MEDI_STOCK_ID))
                    {
                        throw new Exception("Update IS_ACTIVE, MEDI_STOCK_ID cho MEDICINE_BEAN that bai");
                    }
                    string item = DAOWorker.SqlDAO.AddInClause(impMedicines.Select((HIS_IMP_MEST_MEDICINE s) => s.ID).ToList(), "UPDATE HIS_EXP_MEST_MEDICINE SET CK_IMP_MEST_MEDICINE_ID = NULL WHERE %IN_CLAUSE% ", "CK_IMP_MEST_MEDICINE_ID");
                    sqls.Add(item);
                    sqls.Add("DELETE HIS_IMP_MEST_MEDICINE WHERE IMP_MEST_ID = :" + SqlBind.AddP(sqlParams, impMest.ID));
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
                this.hisMedicineBeanUnimport.Rollback();
                this.hisMedicineBeanSplit.RollBack();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
