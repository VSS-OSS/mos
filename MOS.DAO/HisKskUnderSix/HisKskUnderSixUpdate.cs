using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisKskUnderSix
{
    partial class HisKskUnderSixUpdate : EntityBase
    {
        public HisKskUnderSixUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_UNDER_SIX>();
        }

        private BridgeDAO<HIS_KSK_UNDER_SIX> bridgeDAO;

        public bool Update(HIS_KSK_UNDER_SIX data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_KSK_UNDER_SIX> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
