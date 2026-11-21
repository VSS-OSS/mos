using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisImpMest.Aggr
{
    class DeleteImpMestProcessor : BusinessBase
    {
        internal DeleteImpMestProcessor()
            : base()
        {

        }

        internal DeleteImpMestProcessor(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(List<HIS_IMP_MEST_MEDICINE> allMedicines, List<HIS_IMP_MEST_MATERIAL> allMaterials, List<HIS_IMP_MEST_MEDICINE> deleteMedicines, List<HIS_IMP_MEST_MATERIAL> deleteMaterials, ref List<long> idDeletes, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (IsNotNullOrEmpty(deleteMedicines) || IsNotNullOrEmpty(deleteMaterials))
                {
                    List<long> list = new List<long>();
                    if (IsNotNullOrEmpty(deleteMaterials))
                    {
                        list.AddRange(deleteMaterials.Select((HIS_IMP_MEST_MATERIAL s) => s.IMP_MEST_ID).Distinct().ToList());
                        sqls.Add(DAOWorker.SqlDAO.AddInClause(deleteMaterials.Select((HIS_IMP_MEST_MATERIAL s) => s.ID).ToList(), "DELETE HIS_IMP_MEST_MATERIAL WHERE %IN_CLAUSE% ", "ID"));
                    }
                    if (IsNotNullOrEmpty(deleteMedicines))
                    {
                        list.AddRange(deleteMedicines.Select((HIS_IMP_MEST_MEDICINE s) => s.IMP_MEST_ID).Distinct().ToList());
                        sqls.Add(DAOWorker.SqlDAO.AddInClause(deleteMedicines.Select((HIS_IMP_MEST_MEDICINE s) => s.ID).ToList(), "DELETE HIS_IMP_MEST_MEDICINE WHERE %IN_CLAUSE% ", "ID"));
                    }
                    list = list.Distinct().ToList();
                    foreach (long impMestId in list)
                    {
                        List<HIS_IMP_MEST_MEDICINE> mediDeletes = deleteMedicines?.Where((HIS_IMP_MEST_MEDICINE o) => o.IMP_MEST_ID == impMestId).ToList();
                        List<HIS_IMP_MEST_MATERIAL> mateDeletes = deleteMaterials?.Where((HIS_IMP_MEST_MATERIAL o) => o.IMP_MEST_ID == impMestId).ToList();
                        List<HIS_IMP_MEST_MEDICINE> list2 = allMedicines?.Where((HIS_IMP_MEST_MEDICINE o) => o.IMP_MEST_ID == impMestId).ToList();
                        List<HIS_IMP_MEST_MATERIAL> list3 = allMaterials?.Where((HIS_IMP_MEST_MATERIAL o) => o.IMP_MEST_ID == impMestId).ToList();
                        if ((IsNotNullOrEmpty(mediDeletes) || !IsNotNullOrEmpty(list2)) && (!IsNotNullOrEmpty(mediDeletes) || !list2.Any((HIS_IMP_MEST_MEDICINE a) => !mediDeletes.Exists((HIS_IMP_MEST_MEDICINE e) => e.ID == a.ID))) && (IsNotNullOrEmpty(mateDeletes) || !IsNotNullOrEmpty(list3)) && (!IsNotNullOrEmpty(mateDeletes) || !list3.Any((HIS_IMP_MEST_MATERIAL a) => !mateDeletes.Exists((HIS_IMP_MEST_MATERIAL e) => e.ID == a.ID))))
                        {
                            sqls.Add("DELETE HIS_IMP_MEST WHERE ID = :" + SqlBind.AddP(sqlParams, impMestId));
                            idDeletes.Add(impMestId);
                        }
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
    }
}
