using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisMachineInspection
{
    partial class HisMachineInspectionUpdate : EntityBase
    {
        public HisMachineInspectionUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MACHINE_INSPECTION>();
        }

        private BridgeDAO<HIS_MACHINE_INSPECTION> bridgeDAO;

        public bool Update(HIS_MACHINE_INSPECTION data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_MACHINE_INSPECTION> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
