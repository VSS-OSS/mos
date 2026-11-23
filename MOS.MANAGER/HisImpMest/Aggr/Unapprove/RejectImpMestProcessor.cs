using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisImpMestMaterial;
using MOS.MANAGER.HisImpMestMedicine;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisImpMest.Aggr.Unapprove
{
    /// <summary>
    /// Xu ly de huy cac phieu nhap luu thuoc/vat tu bi tu choi duyet khi thuc hien duyet
    /// </summary>
    public class RejectImpMestProcessor : BusinessBase
    {
        internal RejectImpMestProcessor()
            : base()
        {
        }

        internal RejectImpMestProcessor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(List<HIS_IMP_MEST> rejectedItemImpMests, ref List<string> sqls)
        {
            bool flag = false;
            try
            {
                if (IsNotNullOrEmpty(rejectedItemImpMests))
                {
                    List<long> elements = rejectedItemImpMests.Select((HIS_IMP_MEST o) => o.ID).ToList();
                    string item = DAOWorker.SqlDAO.AddInClause(elements, "DELETE FROM HIS_IMP_MEST_MEDICINE WHERE %IN_CLAUSE% ", "IMP_MEST_ID");
                    string item2 = DAOWorker.SqlDAO.AddInClause(elements, "DELETE FROM HIS_IMP_MEST_MATERIAL WHERE %IN_CLAUSE% ", "IMP_MEST_ID");
                    string item3 = DAOWorker.SqlDAO.AddInClause(elements, "DELETE FROM HIS_IMP_MEST WHERE %IN_CLAUSE% ", "ID");
                    sqls.Add(item);
                    sqls.Add(item2);
                    sqls.Add(item3);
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
