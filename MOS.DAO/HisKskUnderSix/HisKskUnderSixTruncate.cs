using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisKskUnderSix
{
    partial class HisKskUnderSixTruncate : EntityBase
    {
        public HisKskUnderSixTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_UNDER_SIX>();
        }

        private BridgeDAO<HIS_KSK_UNDER_SIX> bridgeDAO;

        public bool Truncate(HIS_KSK_UNDER_SIX data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_KSK_UNDER_SIX> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
