using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.Aggr.Approve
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

        internal bool Run(long aggrExpMestId, string loginName, string userName, long? time, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            try
            {
                long? date = time - time % 1000000;
                string sqlExpMest = ("UPDATE HIS_EXP_MEST SET EXP_MEST_STT_ID = " + IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE + ", LAST_APPROVAL_TIME = :" + SqlBind.AddP(sqlParams, time) + ", LAST_APPROVAL_LOGINNAME = :" + SqlBind.AddP(sqlParams, loginName ?? "") + ", LAST_APPROVAL_USERNAME = :" + SqlBind.AddP(sqlParams, userName ?? "") + ", LAST_APPROVAL_DATE = :" + SqlBind.AddP(sqlParams, date) + " WHERE AGGR_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, aggrExpMestId));
                string sqlServiceReq = ("UPDATE HIS_SERVICE_REQ SET SERVICE_REQ_STT_ID = " + IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL + ", EXECUTE_LOGINNAME = :" + SqlBind.AddP(sqlParams, loginName ?? "") + ", EXECUTE_USERNAME = :" + SqlBind.AddP(sqlParams, userName ?? "") + " WHERE ID IN (SELECT SERVICE_REQ_ID FROM HIS_EXP_MEST WHERE AGGR_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, aggrExpMestId) + ")");

                sqls.Add(sqlExpMest);
                sqls.Add(sqlServiceReq);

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
