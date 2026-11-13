using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisAppointmentSO : StagingObjectBase
    {
        public HisAppointmentSO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_APPOINTMENT, bool>>> listHisAppointmentExpression = new List<System.Linq.Expressions.Expression<Func<HIS_APPOINTMENT, bool>>>();
    }
}
