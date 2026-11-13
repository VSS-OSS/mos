using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisReceivingReport
{
    partial class HisReceivingReportUpdate : EntityBase
    {
        public HisReceivingReportUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_RECEIVING_REPORT>();
        }

        private BridgeDAO<HIS_RECEIVING_REPORT> bridgeDAO;

        public bool Update(HIS_RECEIVING_REPORT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_RECEIVING_REPORT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
