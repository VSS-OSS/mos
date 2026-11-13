using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisPreparationsBlood
{
    partial class HisPreparationsBloodTruncate : EntityBase
    {
        public HisPreparationsBloodTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PREPARATIONS_BLOOD>();
        }

        private BridgeDAO<HIS_PREPARATIONS_BLOOD> bridgeDAO;

        public bool Truncate(HIS_PREPARATIONS_BLOOD data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_PREPARATIONS_BLOOD> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
