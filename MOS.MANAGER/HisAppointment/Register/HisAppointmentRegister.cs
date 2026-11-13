using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisAppointment.Register
{
    internal class HisAppointmentRegister : BusinessBase
    {
        private HisAppointmentCreate appointmentCreate;
        internal HisAppointmentRegister()
            : base()
        {
            this.appointmentCreate = new HisAppointmentCreate(param);
        }

        internal HisAppointmentRegister(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.appointmentCreate = new HisAppointmentCreate(param);
        }

        internal bool Run(HisAppointmentRegisterSDO data, ref HisAppointmentRegisterResultSDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisAppointmentRegisterCheck checker = new HisAppointmentRegisterCheck(param);
                valid = valid && checker.VerifyData(data);
                if (valid)
                {
                    HIS_APPOINTMENT appoint = new HIS_APPOINTMENT();
                    string fullName = data.FullName.Trim();
                    int idx = fullName.LastIndexOf(' ');
                    if (idx > 0)
                    {
                        appoint.LAST_NAME = fullName.Substring(0, idx).ToUpper();
                        appoint.FIRST_NAME = fullName.Substring(idx + 1).Trim().ToUpper();
                    }
                    else
                    {
                        appoint.FIRST_NAME = fullName.ToUpper();
                    }
                    appoint.APPOINTMENT_DATE = data.AppointmentTime - (data.AppointmentTime % 1000000);
                    appoint.APPOINTMENT_TIME = data.AppointmentTime;
                    appoint.GENDER_ID = data.GenderId;
                    appoint.DOB = data.Dob;
                    appoint.ADDRESS = data.FullAddress;
                    appoint.SYMPTOM = data.Symptom;
                    appoint.PHONE = data.Phone;
                    appoint.EMAIL = data.Email;
                    appoint.STATUS = HisAppointmentCFG.HIS_APPOINTMENT_STT_REQUEST;
                    if (!appointmentCreate.Create(appoint))
                    {
                        throw new Exception("appointmentCreate");
                    }
                    result = true;
                    resultData = new HisAppointmentRegisterResultSDO
                    {
                        AppointmentCode = appoint.APPOINTMENT_CODE
                    };
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

    }
}
