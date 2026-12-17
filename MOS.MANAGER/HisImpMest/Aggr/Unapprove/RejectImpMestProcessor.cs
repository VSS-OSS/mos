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

        //them sqlParams: bind IN-list (thay AddInClause); ben goi Execute(sqls, sqlParams)
        internal bool Run(List<HIS_IMP_MEST> rejectedItemImpMests, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool result = false;
            try
            {
                if (IsNotNullOrEmpty(rejectedItemImpMests))
                {
                    List<long> ids = rejectedItemImpMests.Select(o => o.ID).ToList();
                    
                    //SqlBind.AddIn tu chia khoi 1000 (truoc day IN (string.Join) -> ORA-01795 khi > 1000 phieu)
                    string sqlImpMestMedicine = "DELETE FROM HIS_IMP_MEST_MEDICINE WHERE " + SqlBind.AddIn(sqlParams, "IMP_MEST_ID", ids);
                    string sqlImpMestMaterial = "DELETE FROM HIS_IMP_MEST_MATERIAL WHERE " + SqlBind.AddIn(sqlParams, "IMP_MEST_ID", ids);
                    string sqlImpMest = "DELETE FROM HIS_IMP_MEST WHERE " + SqlBind.AddIn(sqlParams, "ID", ids);

                    sqls.Add(sqlImpMestMedicine);
                    sqls.Add(sqlImpMestMaterial);
                    sqls.Add(sqlImpMest);
                }
                
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
