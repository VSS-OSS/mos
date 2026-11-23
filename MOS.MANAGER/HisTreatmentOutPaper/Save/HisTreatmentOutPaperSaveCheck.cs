using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using System;

namespace MOS.MANAGER.HisTreatmentOutPaper.Save
{
    class HisTreatmentOutPaperSaveCheck : BusinessBase
    {
        internal HisTreatmentOutPaperSaveCheck()
            : base()
        {
        }

        internal HisTreatmentOutPaperSaveCheck(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Only checks that the treatment exists. Lock / finish / fee-lock states are intentionally
        /// not checked: the discharge paper can be edited in every treatment state.
        /// </summary>
        internal bool IsValid(HisTreatmentOutPaperSDO data, ref HIS_TREATMENT treatment)
        {
            bool valid = true;
            try
            {
                if (data == null || data.TreatmentId <= 0)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                    return false;
                }

                treatment = new HisTreatmentGet().GetById(data.TreatmentId);
                if (treatment == null)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_DuLieuKhongHopLe);
                    return false;
                }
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
