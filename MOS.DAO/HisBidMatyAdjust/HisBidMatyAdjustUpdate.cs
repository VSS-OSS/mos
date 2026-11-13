using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisBidMatyAdjust
{
    partial class HisBidMatyAdjustUpdate : EntityBase
    {
        public HisBidMatyAdjustUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BID_MATY_ADJUST>();
        }

        private BridgeDAO<HIS_BID_MATY_ADJUST> bridgeDAO;

        public bool Update(HIS_BID_MATY_ADJUST data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_BID_MATY_ADJUST> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
