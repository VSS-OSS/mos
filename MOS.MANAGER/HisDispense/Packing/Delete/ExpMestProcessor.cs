using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisDispense.Packing.Delete
{
    class ExpMestProcessor : BusinessBase
    {
        internal ExpMestProcessor()
            : base()
        {

        }

        internal ExpMestProcessor(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HIS_EXP_MEST expMest, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (sqlParams == null)
                {
                    sqlParams = new Dictionary<string, object>();
                }
                sqls.Add("DELETE HIS_EXP_MEST WHERE ID = :" + SqlBind.AddP(sqlParams, expMest.ID));
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }
    }
}
