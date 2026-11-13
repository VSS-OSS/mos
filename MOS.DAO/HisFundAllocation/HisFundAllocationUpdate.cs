using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisFundAllocation
{
    partial class HisFundAllocationUpdate : EntityBase
    {
        public HisFundAllocationUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_FUND_ALLOCATION>();
        }

        private BridgeDAO<HIS_FUND_ALLOCATION> bridgeDAO;

        public bool Update(HIS_FUND_ALLOCATION data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_FUND_ALLOCATION> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
