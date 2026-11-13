using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Update.UpdateGuaranteeInfo
{
    class UpdateGuaranteeInfoCheck : BusinessBase
    {
        internal UpdateGuaranteeInfoCheck()
            : base()
        {
        }

        internal UpdateGuaranteeInfoCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool IsValidCheck(UpdateGuaranteeInfoSDO data, ref HIS_TREATMENT treatment)
        {
            bool valid = true;
            try
            {
                if (IsNotNull(data) && data.TreatmentId > 0)
                {
                    treatment = new HisTreatmentGet().GetById(data.TreatmentId);
                    if (treatment == null)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_DuLieuKhongHopLe);
                        return false;
                    }
                }
                else
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_DuLieuKhongHopLe);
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
