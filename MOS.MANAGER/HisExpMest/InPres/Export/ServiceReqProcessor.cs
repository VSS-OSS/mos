using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReq.Common.Validate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.InPres.Export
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


        internal bool Run(HIS_EXP_MEST expMest, string loginname, string username, long finishTime, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            try
            {
                if (IsNotNull(expMest) && expMest.SERVICE_REQ_ID.HasValue)
                {
                    // Validate thoi gian VTYT - PT truoc khi set FINISH_TIME
                    HIS_SERVICE_REQ vtytServiceReq = new HisServiceReqGet().GetById(expMest.SERVICE_REQ_ID.Value);
                    if (vtytServiceReq != null && vtytServiceReq.PARENT_ID.HasValue
                        && (vtytServiceReq.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT
                            || vtytServiceReq.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONTT))
                    {
                        vtytServiceReq.FINISH_TIME = finishTime;
                        HIS_SERVICE_REQ ptServiceReq = new HisServiceReqGet().GetById(vtytServiceReq.PARENT_ID.Value);
                        if (!new HisServiceReqVtytTimeCheck(param).Check(vtytServiceReq, ptServiceReq))
                        {
                            return false;
                        }
                    }

                    string sqlServiceReq = "UPDATE HIS_SERVICE_REQ SET SERVICE_REQ_STT_ID = " + IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT
                        + ", FINISH_TIME = :" + SqlBind.AddP(sqlParams, finishTime)
                        + ", EXECUTE_LOGINNAME = :" + SqlBind.AddP(sqlParams, loginname)
                        + ", EXECUTE_USERNAME = :" + SqlBind.AddP(sqlParams, username)
                        + " WHERE ID = :" + SqlBind.AddP(sqlParams, expMest.SERVICE_REQ_ID.Value);
                    sqls.Add(sqlServiceReq);
                }
                return true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
        }
    }
}
