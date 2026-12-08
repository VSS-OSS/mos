using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        /// <summary>
        /// Bind ID vao sqlParams (ben goi Execute(sqls, sqlParams)).
        /// </summary>
        internal bool Run(List<HIS_IMP_MEST_MEDICINE> allMedicines, List<HIS_IMP_MEST_MATERIAL> allMaterials, List<HIS_IMP_MEST_MEDICINE> deleteMedicines, List<HIS_IMP_MEST_MATERIAL> deleteMaterials, ref List<long> idDeletes, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool result = false;
            try
            {
                if (IsNotNullOrEmpty(deleteMedicines) || IsNotNullOrEmpty(deleteMaterials))
                {
                    List<long> impMestIds = new List<long>();
                    if (IsNotNullOrEmpty(deleteMaterials))
                    {
                        impMestIds.AddRange(deleteMaterials.Select(s => s.IMP_MEST_ID).Distinct().ToList());
                        sqls.Add("DELETE HIS_IMP_MEST_MATERIAL WHERE " + SqlBind.AddIn(sqlParams, "ID", deleteMaterials.Select(s => s.ID).ToList()));
                    }
                    if (IsNotNullOrEmpty(deleteMedicines))
                    {
                        impMestIds.AddRange(deleteMedicines.Select(s => s.IMP_MEST_ID).Distinct().ToList());
                        sqls.Add("DELETE HIS_IMP_MEST_MEDICINE WHERE " + SqlBind.AddIn(sqlParams, "ID", deleteMedicines.Select(s => s.ID).ToList()));
                    }
                    impMestIds = impMestIds.Distinct().ToList();
                    foreach (var impMestId in impMestIds)
                    {
                        var mediDeletes = deleteMedicines != null ? deleteMedicines.Where(o => o.IMP_MEST_ID == impMestId).ToList() : null;
                        var mateDeletes = deleteMaterials != null ? deleteMaterials.Where(o => o.IMP_MEST_ID == impMestId).ToList() : null;
                        var mediAlls = allMedicines != null ? allMedicines.Where(o => o.IMP_MEST_ID == impMestId).ToList() : null;
                        var mateAlls = allMaterials != null ? allMaterials.Where(o => o.IMP_MEST_ID == impMestId).ToList() : null;

                        if (!IsNotNullOrEmpty(mediDeletes) && IsNotNullOrEmpty(mediAlls))
                            continue;
                        if (IsNotNullOrEmpty(mediDeletes) && mediAlls.Any(a => !mediDeletes.Exists(e => e.ID == a.ID)))
                        {
                            continue;
                        }

                        if (!IsNotNullOrEmpty(mateDeletes) && IsNotNullOrEmpty(mateAlls))
                            continue;
                        if (IsNotNullOrEmpty(mateDeletes) && mateAlls.Any(a => !mateDeletes.Exists(e => e.ID == a.ID)))
                        {
                            continue;
                        }
                        sqls.Add("DELETE HIS_IMP_MEST WHERE ID = :" + SqlBind.AddP(sqlParams, impMestId));
                        idDeletes.Add(impMestId);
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
    }
}
