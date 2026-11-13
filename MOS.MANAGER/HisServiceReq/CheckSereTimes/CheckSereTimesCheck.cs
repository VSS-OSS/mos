using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.CheckSereTimes
{
    class CheckSereTimesCheck : BusinessBase
    {
        internal CheckSereTimesCheck()
            : base()
        {
        }

        internal CheckSereTimesCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool VerifyRequireField(HisServiceReqCheckSereTimesSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!IsGreaterThanZero(data.TreatmentId)) throw new ArgumentNullException("data.TreatmentId");
                if (!IsNotNullOrEmpty(data.Loginnames)) throw new ArgumentNullException("data.Loginnames");
                if (!IsNotNullOrEmpty(data.SereTimes)) throw new ArgumentNullException("data.SereTimes");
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
