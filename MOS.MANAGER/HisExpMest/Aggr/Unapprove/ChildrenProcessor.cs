using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMest.Common.Get;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.Aggr.Unapprove
{
    class ChildrenProcessor : BusinessBase
    {
        internal ChildrenProcessor()
            : base()
        {
        }

        internal ChildrenProcessor(CommonParam paramCreate)
            : base(paramCreate)
        {
        }

        /// <summary>
        /// Cap nhat trang thai cua cac don noi tru va service_req tuong ung
        /// </summary>
        /// <param name="expMest"></param>
        internal bool Run(long parentId, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                string item = "UPDATE HIS_SERVICE_REQ SR  SET SR.EXECUTE_LOGINNAME = NULL, SR.EXECUTE_USERNAME = NULL, SR.START_TIME = NULL, SR.SERVICE_REQ_STT_ID = " + 1L + "  WHERE EXISTS (SELECT 1 FROM HIS_EXP_MEST EXP               WHERE EXP.AGGR_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, parentId) + "                 AND EXP.EXP_MEST_TYPE_ID = " + 9L + "                 AND EXP.SERVICE_REQ_ID = SR.ID)";
                sqls.Add(item);
                string item2 = "UPDATE HIS_EXP_MEST SET EXP_MEST_STT_ID = " + 2L + ",  LAST_APPROVAL_TIME = NULL, LAST_APPROVAL_LOGINNAME = NULL, LAST_APPROVAL_USERNAME = NULL, LAST_APPROVAL_DATE = NULL   WHERE AGGR_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, parentId) + " AND EXP_MEST_TYPE_ID = " + 9L + " ";
                sqls.Add(item2);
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
