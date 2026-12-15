using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisMediStockPeriod.Unapprove
{
    class ImpMestProcessor : BusinessBase
    {
        internal ImpMestProcessor(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HIS_IMP_MEST impMest, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool result = false;
            try
            {
                if (impMest != null)
                {
                    if (sqlParams == null) sqlParams = new Dictionary<string, object>();
                    string sql = "DELETE HIS_IMP_MEST WHERE ID = :" + SqlBind.AddP(sqlParams, impMest.ID);
                    sqls.Add(sql);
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
