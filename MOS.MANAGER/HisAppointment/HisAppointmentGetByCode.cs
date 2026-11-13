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
        internal HIS_APPOINTMENT GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisAppointmentFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_APPOINTMENT GetByCode(string code, HisAppointmentFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAppointmentDAO.GetByCode(code, filter.Query());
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
