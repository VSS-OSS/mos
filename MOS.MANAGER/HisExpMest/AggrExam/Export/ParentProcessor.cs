using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.AggrExam.Export
{
    class ParentProcessor : BusinessBase
    {
        private long? recentExpMestId;
        private long? old_last_time = null;
        string old_loginname = null;
        string old_username = null;

        internal ParentProcessor()
            : base()
        {
        }

        internal ParentProcessor(CommonParam paramCreate)
            : base(paramCreate)
        {
        }

        public bool Run(HIS_EXP_MEST expMest, long expTime, string loginname, string username)
        {
            try
            {
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string query = "UPDATE HIS_EXP_MEST PARENT SET PARENT.IS_EXPORT_EQUAL_APPROVE = 1, PARENT.EXP_MEST_STT_ID = :" + SqlBind.AddP(sqlParams, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE) + ", PARENT.FINISH_TIME = :" + SqlBind.AddP(sqlParams, expTime) + ", PARENT.LAST_EXP_LOGINNAME = :" + SqlBind.AddP(sqlParams, loginname) + ", PARENT.LAST_EXP_USERNAME = :" + SqlBind.AddP(sqlParams, username) + ", PARENT.LAST_EXP_TIME = :" + SqlBind.AddP(sqlParams, expTime) + " WHERE PARENT.ID = :" + SqlBind.AddP(sqlParams, expMest.ID);
                if (!DAOWorker.SqlDAO.Execute(query, sqlParams))
                {
                    LogSystem.Warn("Cap nhat trang thai cua phieu linh sang hoan thanh bi that bai");
                    return false;
                }
                this.old_last_time = expMest.LAST_EXP_TIME;
                this.old_loginname = expMest.LAST_EXP_LOGINNAME;
                this.old_username = expMest.LAST_EXP_USERNAME;
                //cap nhat thong tin de tra ve cho ham su dung
                expMest.EXP_MEST_STT_ID = IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE;
                expMest.FINISH_TIME = expTime;
                expMest.LAST_EXP_LOGINNAME = loginname;
                expMest.LAST_EXP_USERNAME = username;
                expMest.LAST_EXP_TIME = expTime;
                this.recentExpMestId = expMest.ID;
                return true;
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                return false;
            }
        }

        internal void Rollback()
        {
            try
            {
                if (this.recentExpMestId.HasValue)
                {
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    string query = "UPDATE HIS_EXP_MEST PARENT SET PARENT.EXP_MEST_STT_ID = :" + SqlBind.AddP(sqlParams, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE) + ", PARENT.FINISH_TIME = null, PARENT.LAST_EXP_LOGINNAME = :" + SqlBind.AddP(sqlParams, this.old_loginname) + ", PARENT.LAST_EXP_USERNAME = :" + SqlBind.AddP(sqlParams, this.old_username) + ", PARENT.LAST_EXP_TIME = :" + SqlBind.AddP(sqlParams, this.old_last_time) + " WHERE PARENT.ID = :" + SqlBind.AddP(sqlParams, this.recentExpMestId.Value) + " ";
                    if (!DAOWorker.SqlDAO.Execute(query, sqlParams))
                    {
                        LogSystem.Warn("Rollback trang thai cua phieu linh bi that bai");
                    }
                    this.recentExpMestId = null;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
