using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReq.Common.Validate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.Aggr.Export
{
    class ChildProcessor : BusinessBase
    {
        private List<long> recentExpMestIds;
        private List<long> recentServiceReqIds;

        internal ChildProcessor()
            : base()
        {
        }

        internal ChildProcessor(CommonParam paramCreate)
            : base(paramCreate)
        {
        }

        internal bool Run(List<HIS_EXP_MEST> children, long finishTime, string loginname, string username)
        {
            try
            {
                if (IsNotNullOrEmpty(children))
                {
                    this.FinishExpMest(children, finishTime, loginname, username);

                    this.FinishServiceReq(children, finishTime);
                }
                return true;
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                return false;
            }
        }


        private void FinishExpMest(List<HIS_EXP_MEST> children, long finishTime, string loginname, string username)
        {
            if (IsNotNullOrEmpty(children))
            {
                List<long> expMestIds = children.Select(o => o.ID).ToList();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string query = "UPDATE HIS_EXP_MEST SET EXP_MEST_STT_ID = :" + SqlBind.AddP(sqlParams, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE) + ", FINISH_TIME = :" + SqlBind.AddP(sqlParams, finishTime) + ", LAST_EXP_LOGINNAME = :" + SqlBind.AddP(sqlParams, loginname) + ", LAST_EXP_USERNAME = :" + SqlBind.AddP(sqlParams, username) + ", LAST_EXP_TIME = :" + SqlBind.AddP(sqlParams, finishTime) + " WHERE " + SqlBind.AddIn(sqlParams, "ID", expMestIds) + " ";
                if (!DAOWorker.SqlDAO.Execute(query, sqlParams))
                {
                    throw new Exception("Cap nhat trang thai exp_mest cac phieu con that bai. Rollback du lieu. Ket thuc nghiep vu");
                }
                this.recentExpMestIds = expMestIds; //phuc vu rollback
            }
        }

        private void FinishServiceReq(List<HIS_EXP_MEST> children, long finishTime)
        {
            List<long> serviceReqIds = children
                .Where(o => o.SERVICE_REQ_ID.HasValue)
                .Select(o => o.SERVICE_REQ_ID.Value).ToList();
            if (IsNotNullOrEmpty(serviceReqIds))
            {
                // Validate thoi gian VTYT - PT truoc khi bulk update FINISH_TIME
                this.ValidateVtytTime(serviceReqIds, finishTime);

                long sttId = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT;
                string loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string userName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                string userTitle = HisEmployeeUtil.GetTitle(loginName);
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string query = "UPDATE HIS_SERVICE_REQ SET SERVICE_REQ_STT_ID = :" + SqlBind.AddP(sqlParams, sttId) + ", FINISH_TIME = :" + SqlBind.AddP(sqlParams, finishTime) + ", EXECUTE_LOGINNAME = :" + SqlBind.AddP(sqlParams, loginName) + ", EXECUTE_USERNAME = :" + SqlBind.AddP(sqlParams, userName) + ", EXECUTE_USER_TITLE = :" + SqlBind.AddP(sqlParams, userTitle) + " WHERE " + SqlBind.AddIn(sqlParams, "ID", serviceReqIds) + " ";
                if (!DAOWorker.SqlDAO.Execute(query, sqlParams))
                {
                    throw new Exception("Cap nhat trang thai service_req cac phieu con that bai. Rollback du lieu. Ket thuc nghiep vu");
                }
                this.recentServiceReqIds = serviceReqIds; //phuc vu rollback
            }
        }

        private void ValidateVtytTime(List<long> serviceReqIds, long finishTime)
        {
            List<HIS_SERVICE_REQ> reqs = new HisServiceReqGet().GetByIds(serviceReqIds);
            if (!IsNotNullOrEmpty(reqs)) return;

            List<HIS_SERVICE_REQ> vtyts = reqs
                .Where(r => r.PARENT_ID.HasValue
                    && (r.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT
                        || r.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONTT))
                .ToList();
            if (vtyts.Count == 0) return;

            List<long> parentIds = vtyts.Select(o => o.PARENT_ID.Value).Distinct().ToList();
            List<HIS_SERVICE_REQ> parents = new HisServiceReqGet().GetByIds(parentIds);

            HisServiceReqVtytTimeCheck vtytChecker = new HisServiceReqVtytTimeCheck(param);
            foreach (HIS_SERVICE_REQ vtyt in vtyts)
            {
                vtyt.FINISH_TIME = finishTime;
                HIS_SERVICE_REQ pt = parents != null
                    ? parents.FirstOrDefault(p => p.ID == vtyt.PARENT_ID.Value)
                    : null;
                if (!vtytChecker.Check(vtyt, pt))
                {
                    throw new Exception("Validate thoi gian VTYT - PT that bai khi xuat phieu gop");
                }
            }
        }

        internal void Rollback()
        {
            try
            {
                this.UnfinishExpMest(this.recentExpMestIds);
                this.UnfinishServiceReq(this.recentServiceReqIds);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void UnfinishExpMest(List<long> expMestIds)
        {
            if (IsNotNullOrEmpty(expMestIds))
            {
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string query = "UPDATE HIS_EXP_MEST SET EXP_MEST_STT_ID = :" + SqlBind.AddP(sqlParams, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE) + ", FINISH_TIME = NULL, LAST_EXP_LOGINNAME = NULL, LAST_EXP_USERNAME = NULL, LAST_EXP_TIME = NULL WHERE " + SqlBind.AddIn(sqlParams, "ID", expMestIds) + " ";
                if (!DAOWorker.SqlDAO.Execute(query, sqlParams))
                {
                    LogSystem.Warn("Rollback trang thai exp_mest cac phieu con that bai. Rollback du lieu. Ket thuc nghiep vu");
                }
                this.recentExpMestIds = null;
            }
        }

        private void UnfinishServiceReq(List<long> serviceReqIds)
        {
            if (IsNotNullOrEmpty(serviceReqIds))
            {
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string query = "UPDATE HIS_SERVICE_REQ SET SERVICE_REQ_STT_ID = :" + SqlBind.AddP(sqlParams, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL) + ", FINISH_TIME = NULL, EXECUTE_LOGINNAME = NULL, EXECUTE_USERNAME = NULL, EXECUTE_USER_TITLE = NULL WHERE " + SqlBind.AddIn(sqlParams, "ID", serviceReqIds) + " ";
                if (!DAOWorker.SqlDAO.Execute(query, sqlParams))
                {
                    LogSystem.Warn("Rollback trang thai service_req cac phieu con that bai. Rollback du lieu. Ket thuc nghiep vu");
                }
                this.recentServiceReqIds = null;
            }
        }
    }
}
