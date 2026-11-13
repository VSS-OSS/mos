using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisReceivingDetail
{
    partial class HisReceivingDetailTruncate : EntityBase
    {
        public HisReceivingDetailTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_RECEIVING_DETAIL>();
        }

        private BridgeDAO<HIS_RECEIVING_DETAIL> bridgeDAO;

        public bool Truncate(HIS_RECEIVING_DETAIL data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_RECEIVING_DETAIL> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
