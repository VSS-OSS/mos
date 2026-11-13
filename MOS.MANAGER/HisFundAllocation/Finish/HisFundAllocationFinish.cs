using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisFundAllocation
{
    /// <summary>
    /// Chot phan bo (api/HisFundAllocation/Finish)
    /// </summary>
    class HisFundAllocationFinish : BusinessBase
    {
        internal HisFundAllocationFinish()
            : base()
        {
        }

        internal HisFundAllocationFinish(CommonParam param)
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

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && HisFundAllocationUtil.VerifyCurrent(param, data.FundAllocationId, data.ModifyTime, ref allocation);
                valid = valid && this.CheckNotFinish(allocation);
                valid = valid && new HisTreatmentCheck(param).VerifyId(allocation.TREATMENT_ID, ref treatment);
                valid = valid && HisFundAllocationUtil.CheckTreatmentUnlock(param, treatment);
                valid = valid && this.CheckCostNotChanged(allocation);
                valid = valid && this.CheckBudget(allocation, treatment);
                valid = valid && HisFundAllocationUtil.CheckNoLiveBill(param, treatment.ID);
                if (valid)
                {
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    sqls.Add("UPDATE HIS_FUND_ALLOCATION SET IS_FINISH = 1"
                        + ", FINISH_LOGINNAME = :" + SqlBind.AddP(ps, loginname)
                        + ", FINISH_USERNAME = :" + SqlBind.AddP(ps, username)
                        + ", FINISH_TIME = :" + SqlBind.AddP(ps, now)
                        + ", MODIFY_TIME = :" + SqlBind.AddP(ps, now)
                        + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                        + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                        + " WHERE ID = :" + SqlBind.AddP(ps, allocation.ID)
                        + " AND NVL(MODIFY_TIME, 0) = :" + SqlBind.AddP(ps, allocation.MODIFY_TIME ?? 0)
                        + " AND IS_FINISH IS NULL AND NVL(IS_CANCEL, 0) <> 1");
                    sqls.Add(HisFundAllocationUtil.SQL__RAISE_IF_NO_ROW_UPDATED);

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

        private bool CheckNotFinish(V_HIS_FUND_ALLOCATION allocation)
        {
            if (allocation.IS_FINISH == Constant.IS_TRUE)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_PhanBoDaChot);
                return false;
            }
            return true;
        }

        private bool CheckCostNotChanged(V_HIS_FUND_ALLOCATION allocation)
        {
            if (allocation.IS_COST_CHANGED == Constant.IS_TRUE)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_ChiPhiThayDoiSauLanLuu);
                return false;
            }
            return true;
        }

        private bool CheckBudget(V_HIS_FUND_ALLOCATION allocation, HIS_TREATMENT treatment)
        {
            if (!treatment.FUND_BUDGET.HasValue || treatment.FUND_BUDGET.Value <= 0)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_HoSoChuaCoHanMuc);
                return false;
            }
            if (allocation.TOTAL_FUND_PRICE > treatment.FUND_BUDGET.Value)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_TongTienBaoHiemVuotHanMuc, HisFundAllocationUtil.FormatMoney(allocation.TOTAL_FUND_PRICE), HisFundAllocationUtil.FormatMoney(treatment.FUND_BUDGET.Value));
                return false;
            }
            return true;
        }

        private void SetMessageWhenFail(V_HIS_FUND_ALLOCATION old)
        {
            V_HIS_FUND_ALLOCATION now = HisFundAllocationUtil.GetViewById(old.ID);
            if (now == null || now.IS_CURRENT != Constant.IS_TRUE || (now.MODIFY_TIME ?? 0) != (old.MODIFY_TIME ?? 0) || now.IS_FINISH == Constant.IS_TRUE)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_PhanBoDaDuocNguoiKhacCapNhat);
            }
            else
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisFundAllocation_CapNhatThatBai);
            }
            HisFundAllocationUtil.LogWhenFail("Chot", old.ID);
        }
    }
}
