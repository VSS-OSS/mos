using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisKskProDriver
{
    partial class HisKskProDriverTruncate : EntityBase
    {
        public HisKskProDriverTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_PRO_DRIVER>();
        }

        private BridgeDAO<HIS_KSK_PRO_DRIVER> bridgeDAO;

        public bool Truncate(HIS_KSK_PRO_DRIVER data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_KSK_PRO_DRIVER> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
