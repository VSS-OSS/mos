using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisExpMest.InPres.Unapprove
{
    class ServiceReqProcessor : BusinessBase
    {
        internal ServiceReqProcessor()
            : base()
        {

        }

        internal ServiceReqProcessor(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HIS_EXP_MEST expMest, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                if (expMest.SERVICE_REQ_ID.HasValue)
                {
                    string item = $"UPDATE HIS_SERVICE_REQ SET SERVICE_REQ_STT_ID = {1L}, EXECUTE_LOGINNAME = NULL, EXECUTE_USERNAME = NULL, START_TIME = NULL WHERE ID = :" + SqlBind.AddP(sqlParams, expMest.SERVICE_REQ_ID.Value);
                    sqls.Add(item);
                }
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
