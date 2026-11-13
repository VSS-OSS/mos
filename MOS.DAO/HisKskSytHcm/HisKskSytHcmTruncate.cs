using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisKskSytHcm
{
    partial class HisKskSytHcmTruncate : EntityBase
    {
        public HisKskSytHcmTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_SYT_HCM>();
        }

        private BridgeDAO<HIS_KSK_SYT_HCM> bridgeDAO;

        public bool Truncate(HIS_KSK_SYT_HCM data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_KSK_SYT_HCM> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
