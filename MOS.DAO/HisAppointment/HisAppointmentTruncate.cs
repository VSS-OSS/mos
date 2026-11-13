using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisAppointment
{
    partial class HisAppointmentTruncate : EntityBase
    {
        public HisAppointmentTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_APPOINTMENT>();
        }

        private BridgeDAO<HIS_APPOINTMENT> bridgeDAO;

        public bool Truncate(HIS_APPOINTMENT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_APPOINTMENT> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
