using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisAppointment
{
    partial class HisAppointmentCreate : EntityBase
    {
        public HisAppointmentCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_APPOINTMENT>();
        }

        private BridgeDAO<HIS_APPOINTMENT> bridgeDAO;

        public bool Create(HIS_APPOINTMENT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_APPOINTMENT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
