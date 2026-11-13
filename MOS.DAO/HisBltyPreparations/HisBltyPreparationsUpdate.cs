using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisBltyPreparations
{
    partial class HisBltyPreparationsUpdate : EntityBase
    {
        public HisBltyPreparationsUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BLTY_PREPARATIONS>();
        }

        private BridgeDAO<HIS_BLTY_PREPARATIONS> bridgeDAO;

        public bool Update(HIS_BLTY_PREPARATIONS data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_BLTY_PREPARATIONS> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
