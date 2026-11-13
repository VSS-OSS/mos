using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepartmentTran;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisMediRecord;
using MOS.MANAGER.HisProgram;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisTransaction;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Update.RequestUnfinish
{
    class HisTreatmentRequestUnfinishCheck : BusinessBase
    {
        internal HisTreatmentRequestUnfinishCheck()
            : base()
        {
        }

        internal HisTreatmentRequestUnfinishCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool VerifyRequireField(HisTreatmentRequestUnfinishSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                //if (string.IsNullOrWhiteSpace(data.ReasonUnfinish)) throw new ArgumentNullException("data.ResonUnfinish");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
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
