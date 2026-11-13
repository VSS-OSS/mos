using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisLocationNode
{
    partial class HisLocationNodeTruncate : EntityBase
    {
        public HisLocationNodeTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_LOCATION_NODE>();
        }

        private BridgeDAO<HIS_LOCATION_NODE> bridgeDAO;

        public bool Truncate(HIS_LOCATION_NODE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_LOCATION_NODE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
