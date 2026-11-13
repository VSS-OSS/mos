using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisReceivingReport
{
    partial class HisReceivingReportTruncate : EntityBase
    {
        public HisReceivingReportTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_RECEIVING_REPORT>();
        }

        private BridgeDAO<HIS_RECEIVING_REPORT> bridgeDAO;

        public bool Truncate(HIS_RECEIVING_REPORT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_RECEIVING_REPORT> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
