using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMestBltyReq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisExpMest.Common.Delete
{
    class ExpMestBltyReqProcessor : BusinessBase
    {

        internal ExpMestBltyReqProcessor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HIS_EXP_MEST expMest, ref List<string> listSql, ref Dictionary<string, object> sqlParams)
        {
            bool flag = false;
            try
            {
                if (expMest != null)
                {
                    List<HIS_EXP_MEST_BLTY_REQ> byExpMestId = new HisExpMestBltyReqGet().GetByExpMestId(expMest.ID);
                    if (IsNotNullOrEmpty(byExpMestId))
                    {
                        foreach (HIS_EXP_MEST_BLTY_REQ item2 in byExpMestId)
                        {
                            if (item2.IS_ACTIVE != 1)
                            {
                                MessageUtil.SetMessage(base.param, Message.Enum.DuLieuDangBiKhoa);
                                LogSystem.Error("Ton tai HIS_EXP_MEST_BLTY_REQ dang bi khoa" + LogUtil.TraceData("matyReq", item2));
                                return false;
                            }
                        }
                        string item = "DELETE HIS_EXP_MEST_BLTY_REQ WHERE EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, expMest.ID);
                        listSql.Add(item);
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
