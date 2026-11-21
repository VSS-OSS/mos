using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisImpMestMaterial;
using MOS.MANAGER.HisMaterial;
using MOS.MANAGER.HisMaterialPaty;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.LibraryBug;

namespace MOS.MANAGER.HisDispense.Packing.Delete
{
    class ImpMestProcessor : BusinessBase
    {
        internal ImpMestProcessor()
            : base()
        {

        }

        internal ImpMestProcessor(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HIS_IMP_MEST impMest, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (sqlParams == null)
                {
                    sqlParams = new Dictionary<string, object>();
                }
                List<HIS_IMP_MEST_MATERIAL> byImpMestId = new HisImpMestMaterialGet().GetByImpMestId(impMest.ID);
                if (IsNotNullOrEmpty(byImpMestId))
                {
                    ProcessImpMestMaterial(impMest, byImpMestId, ref sqls, sqlParams);
                    ProcessMaterialBean(byImpMestId, ref sqls);
                    ProcessMaterial(byImpMestId, ref sqls);
                }
                sqls.Add("DELETE HIS_IMP_MEST WHERE ID = :" + SqlBind.AddP(sqlParams, impMest.ID));
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }


        private void ProcessImpMestMaterial(HIS_IMP_MEST impMest, List<HIS_IMP_MEST_MATERIAL> impMestMaterials, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            bool flag = true;
            HisImpMestMaterialCheck hisImpMestMaterialCheck = new HisImpMestMaterialCheck(base.param);
            foreach (HIS_IMP_MEST_MATERIAL impMestMaterial in impMestMaterials)
            {
                flag = flag && hisImpMestMaterialCheck.IsUnLock(impMestMaterial);
            }
            if (!flag)
            {
                throw new Exception("HisImpMestMaterialCheck. Ket thuc nghiep vu.");
            }
            string item = "DELETE HIS_IMP_MEST_MATERIAL WHERE IMP_MEST_ID = :" + SqlBind.AddP(sqlParams, impMest.ID);
            sqls.Add(item);
        }

        private void ProcessMaterialBean(List<HIS_IMP_MEST_MATERIAL> impMestMaterials, ref List<string> sqls)
        {
            string deleteMaterialBean = DAOWorker.SqlDAO.AddInClause(impMestMaterials.Select(s => s.MATERIAL_ID).ToList(), "DELETE HIS_MATERIAL_BEAN WHERE %IN_CLAUSE% ", "MATERIAL_ID");
            sqls.Add(deleteMaterialBean);
        }

        private void ProcessMaterial(List<HIS_IMP_MEST_MATERIAL> impMestMaterials, ref List<string> sqls)
        {
            bool valid = true;
            List<long> listMaterialId = impMestMaterials.Select(s => s.MATERIAL_ID).ToList();
            List<HIS_MATERIAL_PATY> listMaterialPaty = new HisMaterialPatyGet().GetByMaterialIds(listMaterialId);
            if (IsNotNullOrEmpty(listMaterialPaty))
            {
                HisMaterialPatyCheck patyChecker = new HisMaterialPatyCheck(param);
                foreach (var paty in listMaterialPaty)
                {
                    valid = valid && IsNotNull(paty) && IsGreaterThanZero(paty.ID);
                    valid = valid && patyChecker.IsUnLock(paty.ID);
                }
                if (!valid)
                {
                    throw new Exception("Ket thuc nghiep vu.");
                }
                string deleteMaterialPaty = DAOWorker.SqlDAO.AddInClause(listMaterialId, "DELETE HIS_MATERIAL_PATY WHERE %IN_CLAUSE% ", "MATERIAL_ID");
                sqls.Add(deleteMaterialPaty);
            }

            List<HIS_MATERIAL> listMaterial = new HisMaterialGet().GetByIds(listMaterialId);
            if (listMaterial == null || listMaterial.Count == 0)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                throw new Exception("Khong lay duoc HIS_MATERIAL theo listMaterialId" + LogUtil.TraceData("listMaterialId", listMaterialId));
            }

            HisMaterialCheck materialChecker = new HisMaterialCheck(param);
            foreach (var material in listMaterial)
            {
                valid = valid && IsNotNull(material) && IsGreaterThanZero(material.ID);
                valid = valid && materialChecker.IsUnLock(material);
            }
            if (!valid)
            {
                throw new Exception("Ket thuc nghiep vu");
            }
            string deleteMaterial = DAOWorker.SqlDAO.AddInClause(listMaterialId, "DELETE HIS_MATERIAL WHERE %IN_CLAUSE% ", "ID");
            sqls.Add(deleteMaterial);
        }
    }
}
