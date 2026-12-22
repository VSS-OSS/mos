using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    /// <summary>
    /// Cau hinh phieu moi hoi chan / moi kham chuyen khoa (viec 62670, aiops TK-248)
    /// </summary>
    class HisSpecialistExamCFG
    {
        //So gio hieu luc cua loi moi hoi chan / kham chuyen khoa tinh tu thoi gian moi.
        //Qua han thi khong duoc duyet (van duoc tu choi). Trong, 0 hoac khong phai so duong: khong gioi han
        private const string INVITE_VALID_HOURS_CFG = "MOS.HIS_SPECIALIST_EXAM.INVITE_VALID_HOURS";
        //1: phieu moi hoi chan da duyet khong duoc sua, khong duoc huy duyet khi ho so da co bien ban hoi chan
        //tao tu thoi gian moi tro ve sau
        private const string IS_LOCK_APPROVAL_AFTER_DEBATE_CFG = "MOS.HIS_SPECIALIST_EXAM.IS_LOCK_APPROVAL_AFTER_DEBATE";

        private static long? inviteValidHours;
        public static long INVITE_VALID_HOURS
        {
            get
            {
                if (!inviteValidHours.HasValue)
                {
                    inviteValidHours = GetInviteValidHours();
                }
                return inviteValidHours.Value;
            }
        }

        private static bool? isLockApprovalAfterDebate;
        public static bool IS_LOCK_APPROVAL_AFTER_DEBATE
        {
            get
            {
                if (!isLockApprovalAfterDebate.HasValue)
                {
                    isLockApprovalAfterDebate = ConfigUtil.GetIntConfig(IS_LOCK_APPROVAL_AFTER_DEBATE_CFG) == 1;
                }
                return isLockApprovalAfterDebate.Value;
            }
        }

        private static long GetInviteValidHours()
        {
            long result = 0;
            try
            {
                string value = ConfigUtil.GetStrConfig(INVITE_VALID_HOURS_CFG);
                long hours = 0;
                if (!String.IsNullOrWhiteSpace(value) && long.TryParse(value.Trim(), out hours) && hours > 0)
                {
                    result = hours;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = 0;
            }
            return result;
        }

        public static void Reload()
        {
            inviteValidHours = GetInviteValidHours();
            isLockApprovalAfterDebate = ConfigUtil.GetIntConfig(IS_LOCK_APPROVAL_AFTER_DEBATE_CFG) == 1;
        }
    }
}
