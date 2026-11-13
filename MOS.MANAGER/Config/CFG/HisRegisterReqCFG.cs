using Inventec.Common.Logging;
using System;

namespace MOS.MANAGER.Config
{
    public class HisRegisterReqCFG
    {
        private const string IS_ISSUE_WITH_IDENTITY_CFG = "MOS.HIS_REGISTER_REQ.IS_ISSUE_WITH_IDENTITY";
        private const string MAX_NUM_ORDER_PER_PATIENT_PER_DAY_CFG = "MOS.HIS_REGISTER_REQ.MAX_NUM_ORDER_PER_PATIENT_PER_DAY";

        /// <summary>
        /// Bat/tat nghiep vu "Lay so thu tu co xac dinh nguoi benh".
        /// Khac 1 (ke ca khong co ban ghi) = tat
        /// </summary>
        private static bool? isIssueWithIdentity;
        public static bool IS_ISSUE_WITH_IDENTITY
        {
            get
            {
                if (!isIssueWithIdentity.HasValue)
                {
                    isIssueWithIdentity = ConfigUtil.GetIntConfig(IS_ISSUE_WITH_IDENTITY_CFG) == 1;
                }
                return isIssueWithIdentity.Value;
            }
        }

        /// <summary>
        /// So STT toi da mot nguoi duoc lay trong mot ngay lich, tinh tren toan vien.
        /// 0 hoac rong = khong gioi han
        /// </summary>
        private static int? maxNumOrderPerPatientPerDay;
        public static int MAX_NUM_ORDER_PER_PATIENT_PER_DAY
        {
            get
            {
                if (!maxNumOrderPerPatientPerDay.HasValue)
                {
                    maxNumOrderPerPatientPerDay = ConfigUtil.GetIntConfig(MAX_NUM_ORDER_PER_PATIENT_PER_DAY_CFG);
                }
                return maxNumOrderPerPatientPerDay.Value;
            }
        }

        public static void Reload()
        {
            isIssueWithIdentity = ConfigUtil.GetIntConfig(IS_ISSUE_WITH_IDENTITY_CFG) == 1;
            maxNumOrderPerPatientPerDay = ConfigUtil.GetIntConfig(MAX_NUM_ORDER_PER_PATIENT_PER_DAY_CFG);
        }
    }
}
