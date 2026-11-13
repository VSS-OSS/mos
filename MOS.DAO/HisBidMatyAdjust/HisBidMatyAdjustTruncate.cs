using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisBidMatyAdjust
{
    partial class HisBidMatyAdjustTruncate : EntityBase
    {
        public HisBidMatyAdjustTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BID_MATY_ADJUST>();
        }

        private BridgeDAO<HIS_BID_MATY_ADJUST> bridgeDAO;

        public bool Truncate(HIS_BID_MATY_ADJUST data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_BID_MATY_ADJUST> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
