using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisMachineInspection
{
    partial class HisMachineInspectionTruncate : EntityBase
    {
        public HisMachineInspectionTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MACHINE_INSPECTION>();
        }

        private BridgeDAO<HIS_MACHINE_INSPECTION> bridgeDAO;

        public bool Truncate(HIS_MACHINE_INSPECTION data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_MACHINE_INSPECTION> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
