using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisKskSytHcmM2
{
    partial class HisKskSytHcmM2Truncate : EntityBase
    {
        public HisKskSytHcmM2Truncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_SYT_HCM_M2>();
        }

        private BridgeDAO<HIS_KSK_SYT_HCM_M2> bridgeDAO;

        public bool Truncate(HIS_KSK_SYT_HCM_M2 data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_KSK_SYT_HCM_M2> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
