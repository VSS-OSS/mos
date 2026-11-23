using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMestMaterial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.Common.Delete
{
    class SereServTeinProcessor : BusinessBase
    {
        internal SereServTeinProcessor(CommonParam param)
            : base(param)
        {
        
        }

        internal bool Run(HIS_EXP_MEST expMest, ref List<string> listSql, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (expMest != null)
                {
                    string item = "UPDATE HIS_SERE_SERV_TEIN SET EXP_MEST_ID = NULL WHERE EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, expMest.ID);
                    listSql.Add(item);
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
