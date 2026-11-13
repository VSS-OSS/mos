using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisKskSync
{
    partial class HisKskSyncTruncate : EntityBase
    {
        public HisKskSyncTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_SYNC>();
        }

        private BridgeDAO<HIS_KSK_SYNC> bridgeDAO;

        public bool Truncate(HIS_KSK_SYNC data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_KSK_SYNC> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
