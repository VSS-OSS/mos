using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisExpMest.Common;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisExpMest.Common.Update;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.LibraryBug;

namespace MOS.MANAGER.HisExpMest.AggrExam.Delete
{
    /// <summary>
    /// Xóa phiếu tong hop:
    /// 1. Chỉ ở kho mới cho phép thực hiện
    /// 2. Phiếu chưa duyệt mới cho phép xóa
    /// 3. Cập nhật agg_exp_mest_id của các phiếu con ==> null
    /// </summary>
    class HisExpMestAggrExamTruncate : BusinessBase
    {
        private HisExpMestUpdate hisExpMestUpdate;

        internal HisExpMestAggrExamTruncate()
            : base()
        {
            this.hisExpMestUpdate = new HisExpMestUpdate(param);
        }

        internal HisExpMestAggrExamTruncate(CommonParam paramTruncate)
            : base(paramTruncate)
        {
            this.hisExpMestUpdate = new HisExpMestUpdate(param);
        }

        internal bool Truncate(long id)
        {
            bool flag = false;
            try
            {
                bool flag2 = true;
                HIS_EXP_MEST data = null;
                HisExpMestCheck hisExpMestCheck = new HisExpMestCheck(base.param);
                if (flag2 && hisExpMestCheck.VerifyId(id, ref data) && hisExpMestCheck.IsUnlock(data) && hisExpMestCheck.VerifyStatusForDelete(data))
                {
                    if (data.EXP_MEST_TYPE_ID != 15)
                    {
                        BugUtil.SetBugCode(base.param, Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("Chi co phieu tong hop kham moi duoc thuc hien chuc nang nay" + LogUtil.TraceData("expMest", data));
                    }
                    List<string> list = new List<string>();
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    string item = "UPDATE HIS_EXP_MEST SET AGGR_EXP_MEST_ID = NULL, TDL_AGGR_EXP_MEST_CODE = NULL WHERE AGGR_EXP_MEST_ID = :" + SqlBind.AddP(dictionary, id);
                    list.Add(item);
                    string item2 = "UPDATE HIS_EXP_MEST_MEDICINE SET TDL_AGGR_EXP_MEST_ID = NULL WHERE TDL_AGGR_EXP_MEST_ID = :" + SqlBind.AddP(dictionary, id);
                    list.Add(item2);
                    string item3 = "UPDATE HIS_EXP_MEST_MATERIAL SET TDL_AGGR_EXP_MEST_ID = NULL WHERE TDL_AGGR_EXP_MEST_ID = :" + SqlBind.AddP(dictionary, id);
                    list.Add(item3);
                    string item4 = "DELETE HIS_EXP_MEST WHERE ID = :" + SqlBind.AddP(dictionary, id);
                    list.Add(item4);
                    flag = DAOWorker.SqlDAO.Execute(list, dictionary);
                    if (flag)
                    {
                        new EventLogGenerator(EventLog.Enum.HisExpMest_HuyPhieuXuat).ExpMestCode(data.EXP_MEST_CODE).Run();
                    }
                }
            }
            catch (Exception ex)
            {
                RollbackData();
                LogSystem.Error(ex);
                base.param.HasException = true;
                flag = false;
            }
            return flag;
        }

        private void RollbackData()
        {
            this.hisExpMestUpdate.RollbackData();
        }

    }
}
