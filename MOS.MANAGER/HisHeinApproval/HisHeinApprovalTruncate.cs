using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisFinancePeriod;
using MOS.MANAGER.HisTreatment;
using System;
using System.Linq;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHeinApproval
{
    partial class HisHeinApprovalTruncate : BusinessBase
    {
        internal HisHeinApprovalTruncate()
            : base()
        {
        }

        internal HisHeinApprovalTruncate(CommonParam paramTruncate)
            : base(paramTruncate)
        {
        }

        //Luu y: ko can update sere_serv do truong hein_approval_id trong sere_serv DB 
        //da de tu dong set ve null trong truong hop xoa hein_approval
        internal bool Truncate(long heinApprovalId)
        {
            bool flag = false;
            try
            {
                bool flag2 = true;
                HisHeinApprovalCheck hisHeinApprovalCheck = new HisHeinApprovalCheck(base.param);
                HisTreatmentCheck hisTreatmentCheck = new HisTreatmentCheck(base.param);
                HisFinancePeriodCheck hisFinancePeriodCheck = new HisFinancePeriodCheck(base.param);
                HIS_HEIN_APPROVAL raw = null;
                HIS_TREATMENT data = null;
                flag2 = flag2 && hisHeinApprovalCheck.VerifyId(heinApprovalId, ref raw) && hisHeinApprovalCheck.IsUnLock(raw) && hisTreatmentCheck.VerifyId(raw.TREATMENT_ID, ref data) && hisTreatmentCheck.IsUnLockHein(data);
                if (flag2)
                {
                    V_HIS_CASHIER_ROOM v_HIS_CASHIER_ROOM = HisCashierRoomCFG.DATA.Where((V_HIS_CASHIER_ROOM o) => o.ID == raw.CASHIER_ROOM_ID).FirstOrDefault();
                    if (flag2 && hisFinancePeriodCheck.HasNotFinancePeriod(v_HIS_CASHIER_ROOM.BRANCH_ID, raw.EXECUTE_TIME.Value))
                    {
                        flag = DAOWorker.HisHeinApprovalDAO.Truncate(raw);
                    }
                }
                if (flag)
                {
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    string sql = "UPDATE HIS_TREATMENT SET XML4210_URL = null WHERE ID = :" + SqlBind.AddP(dictionary, data.ID);
                    if (!DAOWorker.SqlDAO.Execute(sql, dictionary))
                    {
                        LogSystem.Error("Cap nhat XML4210 URL cho HIS_TREATMENT that bai");
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                flag = false;
            }
            return flag;
        }
    }
}
