using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisDiet
{
    partial class HisDietTruncate : EntityBase
    {
        public HisDietTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DIET>();
        }

        private BridgeDAO<HIS_DIET> bridgeDAO;

        public bool Truncate(HIS_DIET data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_DIET> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
