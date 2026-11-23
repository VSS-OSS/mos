using AutoMapper;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisImpMestMedicine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisImpMest.Chms
{
    class MedicineProcessor : BusinessBase
    {
        HisImpMestMedicineCreate hisImpMestMedicineCreate;

        internal MedicineProcessor(CommonParam param)
            : base(param)
        {
            this.hisImpMestMedicineCreate = new HisImpMestMedicineCreate(param);
        }


        internal bool Run(HIS_IMP_MEST impMest, List<HIS_EXP_MEST_MEDICINE> hisExpMestMedicines, ref List<HIS_IMP_MEST_MEDICINE> hisImpMestMedicines, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (IsNotNullOrEmpty(hisExpMestMedicines))
                {
                    List<HIS_IMP_MEST_MEDICINE> list = new List<HIS_IMP_MEST_MEDICINE>();
                    Dictionary<long, List<HIS_EXP_MEST_MEDICINE>> dictionary = new Dictionary<long, List<HIS_EXP_MEST_MEDICINE>>();
                    List<IGrouping<long?, HIS_EXP_MEST_MEDICINE>> list2 = (from g in hisExpMestMedicines
                        group g by g.MEDICINE_ID).ToList();
                    foreach (IGrouping<long?, HIS_EXP_MEST_MEDICINE> item3 in list2)
                    {
                        decimal num = item3.Sum((HIS_EXP_MEST_MEDICINE s) => s.AMOUNT);
                        if (!(num <= 0m))
                        {
                            HIS_IMP_MEST_MEDICINE hIS_IMP_MEST_MEDICINE = new HIS_IMP_MEST_MEDICINE();
                            hIS_IMP_MEST_MEDICINE.MEDICINE_ID = item3.Key.Value;
                            hIS_IMP_MEST_MEDICINE.IMP_MEST_ID = impMest.ID;
                            hIS_IMP_MEST_MEDICINE.AMOUNT = num;
                            list.Add(hIS_IMP_MEST_MEDICINE);
                            dictionary[item3.Key.Value] = item3.ToList();
                        }
                    }
                    if (IsNotNullOrEmpty(list))
                    {
                        if (!hisImpMestMedicineCreate.CreateList(list))
                        {
                            throw new Exception("Tao HIS_EXP_MEST_MEDICINE that bai");
                        }
                        foreach (HIS_IMP_MEST_MEDICINE item in list)
                        {
                            List<HIS_EXP_MEST_MEDICINE> list3 = dictionary[item.MEDICINE_ID];
                            list3.ForEach(delegate(HIS_EXP_MEST_MEDICINE o)
                            {
                                o.CK_IMP_MEST_MEDICINE_ID = item.ID;
                            });
                            string item2 = DAOWorker.SqlDAO.AddInClause(list3.Select((HIS_EXP_MEST_MEDICINE s) => s.ID).ToList(), "UPDATE HIS_EXP_MEST_MEDICINE SET CK_IMP_MEST_MEDICINE_ID = :" + SqlBind.AddP(sqlParams, item.ID) + " WHERE %IN_CLAUSE%", "ID");
                            sqls.Add(item2);
                        }
                        hisImpMestMedicines = list;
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
                this.hisImpMestMedicineCreate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
