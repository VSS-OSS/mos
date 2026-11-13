using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisReceivingReport
{
    partial class HisReceivingReportCheck : EntityBase
    {
        public HisReceivingReportCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_RECEIVING_REPORT>();
        }

        private BridgeDAO<HIS_RECEIVING_REPORT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
