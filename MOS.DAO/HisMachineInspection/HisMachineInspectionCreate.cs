using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisMachineInspection
{
    partial class HisMachineInspectionCreate : EntityBase
    {
        public HisMachineInspectionCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MACHINE_INSPECTION>();
        }

        private BridgeDAO<HIS_MACHINE_INSPECTION> bridgeDAO;

        public bool Create(HIS_MACHINE_INSPECTION data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_MACHINE_INSPECTION> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
