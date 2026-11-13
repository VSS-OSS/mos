using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisReceivingReport
{
    partial class HisReceivingReportCreate : EntityBase
    {
        public HisReceivingReportCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_RECEIVING_REPORT>();
        }

        private BridgeDAO<HIS_RECEIVING_REPORT> bridgeDAO;

        public bool Create(HIS_RECEIVING_REPORT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_RECEIVING_REPORT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
