using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisAppointment.Register
{
    internal class HisAppointmentRegisterCheck : BusinessBase
    {
        internal HisAppointmentRegisterCheck()
            : base()
        {

        }

        internal HisAppointmentRegisterCheck(CommonParam paramCheck)
            : base(paramCheck)
        {

        }

        internal bool VerifyData(HisAppointmentRegisterSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (string.IsNullOrWhiteSpace(data.FullName)) throw new ArgumentNullException("data.FullName");
                if (string.IsNullOrWhiteSpace(data.Phone)) throw new ArgumentNullException("data.Phone");
                if (string.IsNullOrWhiteSpace(data.FullAddress)) throw new ArgumentNullException("data.FullAddress");
                if (data.GenderId <= 0 || data.GenderId > 2) throw new ArgumentNullException("data.GenderId");
                if (data.Dob <= 0) throw new ArgumentNullException("data.Dob");
                if (data.AppointmentTime <= 0) throw new ArgumentNullException("data.AppointmentTime");

                long now = Inventec.Common.DateTime.Get.Now().Value;
                if (data.AppointmentTime <= now)
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisVaccinationExam_ThoiGianHenKhamNhoHonHoacBanThoiGianHienTai);
                }

                if (data.Dob > now || data.Dob.ToString().Length != 14)
                {
                    throw new ArgumentNullException("data.Dob");
                }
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
