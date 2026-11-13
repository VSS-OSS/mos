using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisCurrency
{
    partial class HisCurrencyTruncate : EntityBase
    {
        public HisCurrencyTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CURRENCY>();
        }

        private BridgeDAO<HIS_CURRENCY> bridgeDAO;

        public bool Truncate(HIS_CURRENCY data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_CURRENCY> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
