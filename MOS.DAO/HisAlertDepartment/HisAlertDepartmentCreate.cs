using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisAlertDepartment
{
    partial class HisAlertDepartmentCreate : EntityBase
    {
        public HisAlertDepartmentCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ALERT_DEPARTMENT>();
        }

        private BridgeDAO<HIS_ALERT_DEPARTMENT> bridgeDAO;

        public bool Create(HIS_ALERT_DEPARTMENT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_ALERT_DEPARTMENT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
