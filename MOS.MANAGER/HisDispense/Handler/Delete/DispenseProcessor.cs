using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisDispense.Handler.Delete
{
    class DispenseProcessor : BusinessBase
    {
        internal DispenseProcessor()
            : base()
        {

        }

        internal DispenseProcessor(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HIS_DISPENSE dispense, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (sqlParams == null)
                {
                    sqlParams = new Dictionary<string, object>();
                }
                sqls.Add("DELETE HIS_DISPENSE WHERE ID = :" + SqlBind.AddP(sqlParams, dispense.ID));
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
