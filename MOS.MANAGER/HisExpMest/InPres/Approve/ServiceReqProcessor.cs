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

namespace MOS.MANAGER.HisExpMest.InPres.Approve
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

        internal bool Run(HIS_EXP_MEST expMest, string loginName, string userName, long time, ref List<string> sqls, Dictionary<string, object> sqlParams)
        {
            try
            {
                if (expMest.SERVICE_REQ_ID.HasValue)
                {
                    // Validate thoi gian VTYT - PT truoc khi set START_TIME
                    HIS_SERVICE_REQ vtytServiceReq = new HisServiceReqGet().GetById(expMest.SERVICE_REQ_ID.Value);
                    if (vtytServiceReq != null && vtytServiceReq.PARENT_ID.HasValue
                        && (vtytServiceReq.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT
                            || vtytServiceReq.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONTT))
                    {
                        vtytServiceReq.START_TIME = time;
                        HIS_SERVICE_REQ ptServiceReq = new HisServiceReqGet().GetById(vtytServiceReq.PARENT_ID.Value);
                        if (!new HisServiceReqVtytTimeCheck(param).Check(vtytServiceReq, ptServiceReq))
                        {
                            return false;
                        }
                    }

                    string sqlServiceReq = "UPDATE HIS_SERVICE_REQ SET SERVICE_REQ_STT_ID = " + IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL
                        + ", EXECUTE_LOGINNAME = :" + SqlBind.AddP(sqlParams, loginName)
                        + ", EXECUTE_USERNAME = :" + SqlBind.AddP(sqlParams, userName)
                        + ", START_TIME = :" + SqlBind.AddP(sqlParams, time)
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
