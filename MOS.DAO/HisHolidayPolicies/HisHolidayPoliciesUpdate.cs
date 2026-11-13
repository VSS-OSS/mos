using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisHolidayPolicies
{
    partial class HisHolidayPoliciesUpdate : EntityBase
    {
        public HisHolidayPoliciesUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_HOLIDAY_POLICIES>();
        }

        private BridgeDAO<HIS_HOLIDAY_POLICIES> bridgeDAO;

        public bool Update(HIS_HOLIDAY_POLICIES data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_HOLIDAY_POLICIES> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
