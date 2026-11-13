using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisAppointment
{
    partial class HisAppointmentUpdate : EntityBase
    {
        public HisAppointmentUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_APPOINTMENT>();
        }

        private BridgeDAO<HIS_APPOINTMENT> bridgeDAO;

        public bool Update(HIS_APPOINTMENT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_APPOINTMENT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
