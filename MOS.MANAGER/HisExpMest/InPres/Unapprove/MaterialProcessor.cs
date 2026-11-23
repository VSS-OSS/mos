using Inventec.Core;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisExpMest.InPres.Unapprove
{
    class MaterialProcessor : BusinessBase
    {
        internal MaterialProcessor()
            : base()
        {

        }

        internal MaterialProcessor(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(long expMestId, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                string item = "UPDATE HIS_EXP_MEST_MATERIAL SET APPROVAL_TIME = NULL, APPROVAL_LOGINNAME = NULL, APPROVAL_USERNAME = NULL WHERE EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, expMestId);
                sqls.Add(item);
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
