using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSurgQuota
{
    partial class HisSurgQuotaTruncate : EntityBase
    {
        public HisSurgQuotaTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SURG_QUOTA>();
        }

        private BridgeDAO<HIS_SURG_QUOTA> bridgeDAO;

        public bool Truncate(HIS_SURG_QUOTA data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_SURG_QUOTA> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
