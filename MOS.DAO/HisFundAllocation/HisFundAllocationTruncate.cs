using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisFundAllocation
{
    partial class HisFundAllocationTruncate : EntityBase
    {
        public HisFundAllocationTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_FUND_ALLOCATION>();
        }

        private BridgeDAO<HIS_FUND_ALLOCATION> bridgeDAO;

        public bool Truncate(HIS_FUND_ALLOCATION data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_FUND_ALLOCATION> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
