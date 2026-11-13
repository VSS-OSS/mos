using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAppointment
{
    partial class HisAppointmentGet : BusinessBase
    {
        internal HisAppointmentGet()
            : base()
        {

        }

        internal HisAppointmentGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_APPOINTMENT> Get(HisAppointmentFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAppointmentDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_APPOINTMENT GetById(long id)
        {
            try
            {
                return GetById(id, new HisAppointmentFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_APPOINTMENT GetById(long id, HisAppointmentFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAppointmentDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
