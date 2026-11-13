using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisReceivingDetail
{
    partial class HisReceivingDetailUpdate : EntityBase
    {
        public HisReceivingDetailUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_RECEIVING_DETAIL>();
        }

        private BridgeDAO<HIS_RECEIVING_DETAIL> bridgeDAO;

        public bool Update(HIS_RECEIVING_DETAIL data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_RECEIVING_DETAIL> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
