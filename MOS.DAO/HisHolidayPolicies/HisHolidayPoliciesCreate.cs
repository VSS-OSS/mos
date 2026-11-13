using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisHolidayPolicies
{
    partial class HisHolidayPoliciesCreate : EntityBase
    {
        public HisHolidayPoliciesCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_HOLIDAY_POLICIES>();
        }

        private BridgeDAO<HIS_HOLIDAY_POLICIES> bridgeDAO;

        public bool Create(HIS_HOLIDAY_POLICIES data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_HOLIDAY_POLICIES> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
