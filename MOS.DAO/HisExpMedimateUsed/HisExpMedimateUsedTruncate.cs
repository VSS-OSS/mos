using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisExpMedimateUsed
{
    partial class HisExpMedimateUsedTruncate : EntityBase
    {
        public HisExpMedimateUsedTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_EXP_MEDIMATE_USED>();
        }

        private BridgeDAO<HIS_EXP_MEDIMATE_USED> bridgeDAO;

        public bool Truncate(HIS_EXP_MEDIMATE_USED data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_EXP_MEDIMATE_USED> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
