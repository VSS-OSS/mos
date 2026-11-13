using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisEmployee;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Update.UpdateDoctorInfo
{
    class UpdateDoctorInfoCheck: BusinessBase
    {
        internal UpdateDoctorInfoCheck()
            : base()
        {
        }

        internal UpdateDoctorInfoCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool IsValidCheck(UpdateDoctorInfoSDO data, ref HIS_TREATMENT treatment)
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
                    else if (treatment != null && treatment.IS_ACTIVE == Constant.IS_FALSE)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HoSoDaKhoaVienPhi);
                        return false;
                    }
                }

                if (!string.IsNullOrWhiteSpace(data.DoctorLoginname))
                {
                    HIS_EMPLOYEE employee = HisEmployeeCFG.DATA.FirstOrDefault(o => o.IS_ACTIVE == Constant.IS_TRUE && o.LOGINNAME == data.DoctorLoginname && o.IS_DOCTOR == Constant.IS_TRUE);
                    if (employee == null)
                    {
                        MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_TaiKhoanNhanVienKhongPhaiLaBacSi, data.DoctorLoginname);
                        return false;
                    }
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
