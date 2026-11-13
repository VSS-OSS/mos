using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisBankOauth
{
    partial class HisBankOauthTruncate : EntityBase
    {
        public HisBankOauthTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BANK_OAUTH>();
        }

        private BridgeDAO<HIS_BANK_OAUTH> bridgeDAO;

        public bool Truncate(HIS_BANK_OAUTH data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_BANK_OAUTH> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
