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

namespace MOS.MANAGER.HisExpMest.Aggr.Delete
{
    /// <summary>
    /// Xóa phiếu lĩnh:
    /// 1. Chỉ ở kho mới cho phép thực hiện
    /// 2. Phiếu chưa duyệt mới cho phép xóa
    /// 3. Cập nhật agg_exp_mest_id của các phiếu con ==> null
    /// </summary>
    class HisExpMestAggrTruncate : BusinessBase
    {
        private HisExpMestUpdate hisExpMestUpdate;
        private OddExpMestProcessor oddExpMestProcessor;

        internal HisExpMestAggrTruncate()
            : base()
        {
            this.hisExpMestUpdate = new HisExpMestUpdate(param);
            this.oddExpMestProcessor = new OddExpMestProcessor(param);
        }

        internal HisExpMestAggrTruncate(CommonParam paramTruncate)
            : base(paramTruncate)
        {
            hisExpMestUpdate = new HisExpMestUpdate(param);
            this.oddExpMestProcessor = new OddExpMestProcessor(param);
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
                    if (data.EXP_MEST_TYPE_ID != 7)
                    {
                        BugUtil.SetBugCode(base.param, Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("Chi co phieu linh moi duoc thuc hien chuc nang nay" + LogUtil.TraceData("expMest", data));
                    }
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    if (!oddExpMestProcessor.Run(data, ref sqls, ref sqlParams))
                    {
                        throw new Exception("oddExpMestProcessor. Ket thuc nghiep vu");
                    }
                    string item = "UPDATE HIS_EXP_MEST SET AGGR_EXP_MEST_ID = NULL, TDL_AGGR_EXP_MEST_CODE = NULL WHERE AGGR_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, id);
                    sqls.Add(item);
                    string item2 = "UPDATE HIS_EXP_MEST_MEDICINE SET TDL_AGGR_EXP_MEST_ID = NULL WHERE TDL_AGGR_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, id);
                    sqls.Add(item2);
                    string item3 = "UPDATE HIS_EXP_MEST_MATERIAL SET TDL_AGGR_EXP_MEST_ID = NULL WHERE TDL_AGGR_EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, id);
                    sqls.Add(item3);
                    string item4 = "DELETE HIS_EXP_MEST WHERE ID = :" + SqlBind.AddP(sqlParams, id);
                    sqls.Add(item4);
                    flag = DAOWorker.SqlDAO.Execute(sqls, sqlParams);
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
