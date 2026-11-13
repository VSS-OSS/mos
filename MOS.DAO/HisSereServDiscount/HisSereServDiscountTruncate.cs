using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSereServDiscount
{
    partial class HisSereServDiscountTruncate : EntityBase
    {
        public HisSereServDiscountTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERE_SERV_DISCOUNT>();
        }

        private BridgeDAO<HIS_SERE_SERV_DISCOUNT> bridgeDAO;

        public bool Truncate(HIS_SERE_SERV_DISCOUNT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_SERE_SERV_DISCOUNT> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
