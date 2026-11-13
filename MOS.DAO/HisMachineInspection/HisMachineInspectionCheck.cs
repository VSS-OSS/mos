using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisMachineInspection
{
    partial class HisMachineInspectionCheck : EntityBase
    {
        public HisMachineInspectionCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MACHINE_INSPECTION>();
        }

        private BridgeDAO<HIS_MACHINE_INSPECTION> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
