using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisAlertDepartment
{
    partial class HisAlertDepartmentCheck : EntityBase
    {
        public HisAlertDepartmentCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ALERT_DEPARTMENT>();
        }

        private BridgeDAO<HIS_ALERT_DEPARTMENT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
