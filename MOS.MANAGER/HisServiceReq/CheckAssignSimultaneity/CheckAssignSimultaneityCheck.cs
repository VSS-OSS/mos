using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSereServExt;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.CheckAssignSimultaneity
{
    class CheckAssignSimultaneityCheck : BusinessBase
    {
        internal CheckAssignSimultaneityCheck()
            : base()
        {
        }

        internal CheckAssignSimultaneityCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool VerifyRequireField(HisServiceReqCheckAssignSimultaneitySDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!data.TreatmentId.HasValue) throw new ArgumentNullException("data.TreatmentId");
                if (!IsNotNullOrEmpty(data.CheckInfos)) throw new ArgumentNullException("data.CheckInfos");
                if (data.CheckInfos.Any(o => string.IsNullOrWhiteSpace(o.LoginName) || !IsNotNullOrEmpty(o.CheckTimes))) throw new ArgumentNullException("CheckInfos.LoginName/CheckTimes");
            }
            catch (ArgumentNullException ex)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
    }
}
