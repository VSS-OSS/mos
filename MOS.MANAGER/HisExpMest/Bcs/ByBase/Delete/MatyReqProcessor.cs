using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisBcsMatyReqDt;
using MOS.MANAGER.HisBcsMatyReqReq;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMatyReq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisExpMest.Base.BaseCompensationByBase.Delete
{
    class MatyReqProcessor : BusinessBase
    {
        internal MatyReqProcessor(CommonParam param)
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
                        ProcessMetyReq(expMest, byExpMestId, ref sqls, ref sqlParams);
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

        private void ProcessMetyReq(HIS_EXP_MEST expMest, List<HIS_EXP_MEST_MATY_REQ> metyReqs, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            foreach (HIS_EXP_MEST_MATY_REQ metyReq in metyReqs)
            {
                if (metyReq.IS_ACTIVE != 1)
                {
                    MessageUtil.SetMessage(base.param, Message.Enum.DuLieuDangBiKhoa);
                    throw new Exception("Ton tai HIS_EXP_MEST_MATY_REQ dang bi khoa" + LogUtil.TraceData("matyReq", metyReq));
                }
            }
            sqls.Add("DELETE HIS_EXP_MEST_MATY_REQ WHERE EXP_MEST_ID = :" + SqlBind.AddP(sqlParams, expMest.ID));
        }
    }
}
