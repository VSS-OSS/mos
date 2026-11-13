using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Text;

namespace MOS.MANAGER.HisFundAllocation
{
    /// <summary>
    /// Huy phan bo (api/HisFundAllocation/Cancel): danh dau huy moi phien ban chua huy cua ho so, ho so tro ve chua phan bo
    /// </summary>
    class HisFundAllocationCancel : BusinessBase
    {
        internal HisFundAllocationCancel()
            : base()
        {
        }

        internal HisFundAllocationCancel(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisFundAllocationActionSDO data, ref V_HIS_FUND_ALLOCATION resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                V_HIS_FUND_ALLOCATION allocation = null;
                HIS_TREATMENT treatment = null;
                string reason = null;

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && this.CheckReason(data, ref reason);
                valid = valid && HisFundAllocationUtil.VerifyCurrent(param, data.FundAllocationId, data.ModifyTime, ref allocation);
                valid = valid && new HisTreatmentCheck(param).VerifyId(allocation.TREATMENT_ID, ref treatment);
                valid = valid && HisFundAllocationUtil.CheckTreatmentUnlock(param, treatment);
                valid = valid && HisFundAllocationUtil.CheckNoLiveBill(param, treatment.ID);
                if (valid)
                {
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    sqls.Add("UPDATE HIS_FUND_ALLOCATION SET MODIFY_TIME = :" + SqlBind.AddP(ps, now)
                        + " WHERE ID = :" + SqlBind.AddP(ps, allocation.ID)
                        + " AND NVL(MODIFY_TIME, 0) = :" + SqlBind.AddP(ps, allocation.MODIFY_TIME ?? 0)
                        + " AND NVL(IS_CANCEL, 0) <> 1");
                    sqls.Add(HisFundAllocationUtil.SQL__RAISE_IF_NO_ROW_UPDATED);
                    sqls.Add("UPDATE HIS_FUND_ALLOCATION SET IS_CANCEL = 1"
                        + ", CANCEL_LOGINNAME = :" + SqlBind.AddP(ps, loginname)
                        + ", CANCEL_USERNAME = :" + SqlBind.AddP(ps, username)
                        + ", CANCEL_TIME = :" + SqlBind.AddP(ps, now)
                        + ", CANCEL_REASON = :" + SqlBind.AddP(ps, reason)
                        + ", MODIFY_TIME = :" + SqlBind.AddP(ps, now)
                        + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                        + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                        + " WHERE TREATMENT_ID = :" + SqlBind.AddP(ps, allocation.TREATMENT_ID)
                        + " AND NVL(IS_CANCEL, 0) <> 1");

                    if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                    {
                        this.SetMessageWhenFail(allocation);
                        return false;
                    }
                    resultData = HisFundAllocationUtil.GetViewById(allocation.ID);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private bool CheckReason(HisFundAllocationActionSDO data, ref string reason)
        {
            reason = data.CancelReason != null ? data.CancelReason.Trim() : null;
            if (string.IsNullOrEmpty(reason))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_ChuaNhapLyDoHuy);
                return false;
            }
            if (Encoding.UTF8.GetByteCount(reason) > HisFundAllocationUtil.MAX_BYTE__CANCEL_REASON)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_LyDoHuyQuaDai);
                return false;
            }
            return true;
        }

        private void SetMessageWhenFail(V_HIS_FUND_ALLOCATION old)
        {
            V_HIS_FUND_ALLOCATION now = HisFundAllocationUtil.GetViewById(old.ID);
            if (now == null || now.IS_CURRENT != Constant.IS_TRUE || (now.MODIFY_TIME ?? 0) != (old.MODIFY_TIME ?? 0))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_PhanBoDaDuocNguoiKhacCapNhat);
            }
            else
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisFundAllocation_CapNhatThatBai);
            }
            HisFundAllocationUtil.LogWhenFail("Huy", old.ID);
        }
    }
}
