using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisServiceTesa
{
    partial class HisServiceTesaTruncate : EntityBase
    {
        public HisServiceTesaTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_TESA>();
        }

        private BridgeDAO<HIS_SERVICE_TESA> bridgeDAO;

        public bool Truncate(HIS_SERVICE_TESA data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_SERVICE_TESA> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
