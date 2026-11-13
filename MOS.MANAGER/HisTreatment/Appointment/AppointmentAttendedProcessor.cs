using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Appointment
{
    class AppointmentAttendedProcessor: BusinessBase
    {
        private HisTreatmentUpdate hisTreatmentUpdate;
        internal AppointmentAttendedProcessor()
            : base()
        {
            this.hisTreatmentUpdate = new HisTreatmentUpdate(param);
        }

        internal AppointmentAttendedProcessor(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.hisTreatmentUpdate = new HisTreatmentUpdate(param);
        }

        internal bool Run(long patientId)
        {
            bool result = false;
            try
            {
                HisTreatmentFilterQuery filter = new HisTreatmentFilterQuery();
                filter.PATIENT_ID = patientId;
                filter.IS_APPOINTMENT_ATTENDED = false;
                if (HisTreatmentCFG.ALLOWED_APPOINTMENT_DAY_BEFORE > 0)
                {
                    filter.APPOINTMENT_TIME_FROM = Convert.ToInt64(DateTime.Now.AddDays(-HisTreatmentCFG.ALLOWED_APPOINTMENT_DAY_BEFORE).ToString("yyyyMMdd") + "000000");
                }
                else
                {
                    filter.APPOINTMENT_TIME_FROM = Convert.ToInt64(DateTime.Now.AddDays(-0).ToString("yyyyMMdd") + "000000");
                }
                if (HisTreatmentCFG.ALLOWED_APPOINTMENT_DAY_AFTER > 0)
                {
                    filter.APPOINTMENT_TIME_TO = Convert.ToInt64(DateTime.Now.AddDays(+HisTreatmentCFG.ALLOWED_APPOINTMENT_DAY_AFTER).ToString("yyyyMMdd") + "235959");
                }
                List<HIS_TREATMENT> treatments = new HisTreatmentGet().Get(filter);
                if (IsNotNullOrEmpty(treatments))
                {
                    Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                    List<HIS_TREATMENT> befores = Mapper.Map<List<HIS_TREATMENT>>(treatments);
                    treatments.ForEach(o =>
                    {
                        o.IS_APPOINTMENT_ATTENDED = 1;
                    });

                    if (!this.hisTreatmentUpdate.UpdateList(treatments, befores))
                    {
                        throw new Exception("hisTreatmentUpdate. Ket thuc nghiep vu");
                    }

                    result = true;
                }
            }
            catch (Exception ex)
            {
                result = false;
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }
        private void Rollback()
        {
            try
            {
                this.hisTreatmentUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
