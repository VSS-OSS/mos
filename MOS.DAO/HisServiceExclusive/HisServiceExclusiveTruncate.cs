using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisServiceExclusive
{
    partial class HisServiceExclusiveTruncate : EntityBase
    {
        public HisServiceExclusiveTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_EXCLUSIVE>();
        }

        private BridgeDAO<HIS_SERVICE_EXCLUSIVE> bridgeDAO;

        public bool Truncate(HIS_SERVICE_EXCLUSIVE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_SERVICE_EXCLUSIVE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
