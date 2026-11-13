using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisAtcGroup
{
    partial class HisAtcGroupTruncate : EntityBase
    {
        public HisAtcGroupTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ATC_GROUP>();
        }

        private BridgeDAO<HIS_ATC_GROUP> bridgeDAO;

        public bool Truncate(HIS_ATC_GROUP data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_ATC_GROUP> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
