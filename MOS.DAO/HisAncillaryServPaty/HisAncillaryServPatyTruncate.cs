using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisAncillaryServPaty
{
    partial class HisAncillaryServPatyTruncate : EntityBase
    {
        public HisAncillaryServPatyTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ANCILLARY_SERV_PATY>();
        }

        private BridgeDAO<HIS_ANCILLARY_SERV_PATY> bridgeDAO;

        public bool Truncate(HIS_ANCILLARY_SERV_PATY data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_ANCILLARY_SERV_PATY> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
