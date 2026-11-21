using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMestMatyReq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisMediStockPeriod.Unapprove
{
    class ExpMestMatyReqProcessor : BusinessBase
    {
        internal ExpMestMatyReqProcessor(CommonParam param)
            : base(param)
        {
     
        }

        internal bool Run(HIS_EXP_MEST expMest, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (expMest != null)
                {
                    List<HIS_EXP_MEST_MATY_REQ> byExpMestId = new HisExpMestMatyReqGet().GetByExpMestId(expMest.ID);
                    if (IsNotNullOrEmpty(byExpMestId))
                    {
                        foreach (HIS_EXP_MEST_MATY_REQ item2 in byExpMestId)
                        {
                            if (item2.IS_ACTIVE != 1)
                            {
                                MessageUtil.SetMessage(base.param, Message.Enum.DuLieuDangBiKhoa);
                                LogSystem.Error("Ton tai HIS_EXP_MEST_MATY_REQ dang bi khoa" + LogUtil.TraceData("matyReq", item2));
                                return false;
                            }
                        }
                        if (sqlParams == null)
                        {
                            sqlParams = new Dictionary<string, object>();
                        }
                        string item = "DELETE HIS_EXP_MEST_MATY_REQ WHERE EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, expMest.ID);
                        sqls.Add(item);
                    }
                }
                flag = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                flag = false;
                base.param.HasException = true;
            }
            return flag;
        }
    }
}
