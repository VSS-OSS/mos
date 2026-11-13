using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisBltyPreparations
{
    partial class HisBltyPreparationsTruncate : EntityBase
    {
        public HisBltyPreparationsTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BLTY_PREPARATIONS>();
        }

        private BridgeDAO<HIS_BLTY_PREPARATIONS> bridgeDAO;

        public bool Truncate(HIS_BLTY_PREPARATIONS data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_BLTY_PREPARATIONS> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
