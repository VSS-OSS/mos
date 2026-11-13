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
        internal V_HIS_APPOINTMENT GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisAppointmentViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_APPOINTMENT GetViewByCode(string code, HisAppointmentViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAppointmentDAO.GetViewByCode(code, filter.Query());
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
