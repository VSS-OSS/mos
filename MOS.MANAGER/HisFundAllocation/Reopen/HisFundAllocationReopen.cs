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
    /// Sua sau chot (api/HisFundAllocation/Reopen): chep phien ban dang chot thanh phien ban moi chua chot, phien ban cu giu nguyen
    /// </summary>
    class HisFundAllocationReopen : BusinessBase
    {
        internal HisFundAllocationReopen()
            : base()
        {
        }

        internal HisFundAllocationReopen(CommonParam param)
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
                valid = valid && this.CheckFinished(allocation);
                valid = valid && this.CheckFinisher(allocation, loginname);
                valid = valid && new HisTreatmentCheck(param).VerifyId(allocation.TREATMENT_ID, ref treatment);
                valid = valid && HisFundAllocationUtil.CheckTreatmentUnlock(param, treatment);
                valid = valid && HisFundAllocationUtil.CheckNoLiveBill(param, treatment.ID);
                if (valid)
                {
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    long newVersion = allocation.VERSION_NUMBER + 1;
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    sqls.Add("UPDATE HIS_FUND_ALLOCATION SET MODIFY_TIME = :" + SqlBind.AddP(ps, now)
                        + " WHERE ID = :" + SqlBind.AddP(ps, allocation.ID)
                        + " AND NVL(MODIFY_TIME, 0) = :" + SqlBind.AddP(ps, allocation.MODIFY_TIME ?? 0)
                        + " AND IS_FINISH = 1 AND NVL(IS_CANCEL, 0) <> 1");
                    sqls.Add(HisFundAllocationUtil.SQL__RAISE_IF_NO_ROW_UPDATED);
                    sqls.Add("INSERT INTO HIS_FUND_ALLOCATION (ID, CREATE_TIME, MODIFY_TIME, CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, IS_ACTIVE, IS_DELETE,"
                        + " TREATMENT_ID, FUND_ID, FUND_NUMBER, FUND_BUDGET, SURCHARGE_RATIO, VERSION_NUMBER, PREVIOUS_ID, TOTAL_PRICE, TOTAL_FUND_PRICE,"
                        + " TOTAL_PATIENT_PRICE, SURCHARGE_AMOUNT, TOTAL_FUND_PAY, SAVE_LOGINNAME, SAVE_USERNAME, SAVE_TIME)"
                        + " SELECT HIS_FUND_ALLOCATION_SEQ.NEXTVAL, :" + SqlBind.AddP(ps, now) + ", :" + SqlBind.AddP(ps, now)
                        + ", :" + SqlBind.AddP(ps, loginname) + ", :" + SqlBind.AddP(ps, loginname)
                        + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", 1, 0,"
                        + " TREATMENT_ID, FUND_ID, FUND_NUMBER, FUND_BUDGET, SURCHARGE_RATIO, :" + SqlBind.AddP(ps, newVersion) + ", ID, TOTAL_PRICE, TOTAL_FUND_PRICE,"
                        + " TOTAL_PATIENT_PRICE, SURCHARGE_AMOUNT, TOTAL_FUND_PAY, :" + SqlBind.AddP(ps, loginname) + ", :" + SqlBind.AddP(ps, username) + ", :" + SqlBind.AddP(ps, now)
                        + " FROM HIS_FUND_ALLOCATION WHERE ID = :" + SqlBind.AddP(ps, allocation.ID));
                    sqls.Add("INSERT INTO HIS_FUND_ALLOCATION_DT (ID, CREATE_TIME, MODIFY_TIME, CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, IS_ACTIVE, IS_DELETE,"
                        + " FUND_ALLOCATION_ID, SERE_SERV_ID, AMOUNT, PRICE, TOTAL_PRICE, FUND_AMOUNT, FUND_PRICE, FUND_TOTAL_PRICE,"
                        + " PATIENT_AMOUNT, PATIENT_PRICE, PATIENT_TOTAL_PRICE)"
                        + " SELECT HIS_FUND_ALLOCATION_DT_SEQ.NEXTVAL, :" + SqlBind.AddP(ps, now) + ", :" + SqlBind.AddP(ps, now)
                        + ", :" + SqlBind.AddP(ps, loginname) + ", :" + SqlBind.AddP(ps, loginname)
                        + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", 1, 0,"
                        + " (SELECT N.ID FROM HIS_FUND_ALLOCATION N WHERE N.TREATMENT_ID = :" + SqlBind.AddP(ps, allocation.TREATMENT_ID)
                        + " AND N.VERSION_NUMBER = :" + SqlBind.AddP(ps, newVersion) + "),"
                        + " D.SERE_SERV_ID, D.AMOUNT, D.PRICE, D.TOTAL_PRICE, D.FUND_AMOUNT, D.FUND_PRICE, D.FUND_TOTAL_PRICE,"
                        + " D.PATIENT_AMOUNT, D.PATIENT_PRICE, D.PATIENT_TOTAL_PRICE"
                        + " FROM HIS_FUND_ALLOCATION_DT D WHERE D.FUND_ALLOCATION_ID = :" + SqlBind.AddP(ps, allocation.ID));

                    if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                    {
                        this.SetMessageWhenFail(allocation);
                        return false;
                    }
                    resultData = HisFundAllocationUtil.GetCurrent(allocation.TREATMENT_ID);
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

        private bool CheckFinished(V_HIS_FUND_ALLOCATION allocation)
        {
            if (allocation.IS_FINISH != Constant.IS_TRUE)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_PhanBoChuaChot);
                return false;
            }
            return true;
        }

        private bool CheckFinisher(V_HIS_FUND_ALLOCATION allocation, string loginname)
        {
            if (!string.Equals(allocation.FINISH_LOGINNAME, loginname, StringComparison.OrdinalIgnoreCase))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_ChiNguoiChotDuocSuaSauChot, allocation.FINISH_USERNAME ?? allocation.FINISH_LOGINNAME);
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
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisFundAllocation_ThemMoiThatBai);
            }
            HisFundAllocationUtil.LogWhenFail("Sua sau chot", old.ID);
        }
    }
}
