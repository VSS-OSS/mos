using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisHolidayPolicies
{
    partial class HisHolidayPoliciesCheck : EntityBase
    {
        public HisHolidayPoliciesCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_HOLIDAY_POLICIES>();
        }

        private BridgeDAO<HIS_HOLIDAY_POLICIES> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
