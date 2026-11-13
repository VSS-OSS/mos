using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisServiceConsult
{
    partial class HisServiceConsultTruncate : EntityBase
    {
        public HisServiceConsultTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_CONSULT>();
        }

        private BridgeDAO<HIS_SERVICE_CONSULT> bridgeDAO;

        public bool Truncate(HIS_SERVICE_CONSULT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_SERVICE_CONSULT> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
