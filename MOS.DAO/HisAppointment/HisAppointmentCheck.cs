using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisAppointment
{
    partial class HisAppointmentCheck : EntityBase
    {
        public HisAppointmentCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_APPOINTMENT>();
        }

        private BridgeDAO<HIS_APPOINTMENT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
