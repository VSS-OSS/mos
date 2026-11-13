using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisKskSync
{
    partial class HisKskSyncUpdate : EntityBase
    {
        public HisKskSyncUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_SYNC>();
        }

        private BridgeDAO<HIS_KSK_SYNC> bridgeDAO;

        public bool Update(HIS_KSK_SYNC data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_KSK_SYNC> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
