using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisAlertDepartment
{
    partial class HisAlertDepartmentUpdate : EntityBase
    {
        public HisAlertDepartmentUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ALERT_DEPARTMENT>();
        }

        private BridgeDAO<HIS_ALERT_DEPARTMENT> bridgeDAO;

        public bool Update(HIS_ALERT_DEPARTMENT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_ALERT_DEPARTMENT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
