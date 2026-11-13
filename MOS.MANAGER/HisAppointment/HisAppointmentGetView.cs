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
        internal List<V_HIS_APPOINTMENT> GetView(HisAppointmentViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAppointmentDAO.GetView(filter.Query(), param);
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
