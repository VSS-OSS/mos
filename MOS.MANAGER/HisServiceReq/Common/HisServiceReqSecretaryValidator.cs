using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using System;

namespace MOS.MANAGER.HisServiceReq
{
    internal static class HisServiceReqSecretaryValidator
    {
        private const int LOGINNAME_MAX_LENGTH = 50;
        private const int USERNAME_MAX_LENGTH = 100;

        internal static bool IsValid(CommonParam param, string secretaryLoginname, string secretaryUsername)
        {
            try
            {
                if (!string.IsNullOrEmpty(secretaryLoginname)
                    && secretaryLoginname.Length > LOGINNAME_MAX_LENGTH)
                {
                    BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    return false;
                }

                if (!string.IsNullOrEmpty(secretaryUsername)
                    && secretaryUsername.Length > USERNAME_MAX_LENGTH)
                {
                    BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                if (param != null)
                {
                    param.HasException = true;
                }
                return false;
            }
        }
    }
}
