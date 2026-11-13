using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisFundAllocationDt
{
    partial class HisFundAllocationDtTruncate : EntityBase
    {
        public HisFundAllocationDtTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_FUND_ALLOCATION_DT>();
        }

        private BridgeDAO<HIS_FUND_ALLOCATION_DT> bridgeDAO;

        public bool Truncate(HIS_FUND_ALLOCATION_DT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_FUND_ALLOCATION_DT> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
