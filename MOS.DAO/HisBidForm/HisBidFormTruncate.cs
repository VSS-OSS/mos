using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisBidForm
{
    partial class HisBidFormTruncate : EntityBase
    {
        public HisBidFormTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BID_FORM>();
        }

        private BridgeDAO<HIS_BID_FORM> bridgeDAO;

        public bool Truncate(HIS_BID_FORM data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_BID_FORM> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
