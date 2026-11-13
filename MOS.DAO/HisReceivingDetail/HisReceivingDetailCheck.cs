using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisReceivingDetail
{
    partial class HisReceivingDetailCheck : EntityBase
    {
        public HisReceivingDetailCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_RECEIVING_DETAIL>();
        }

        private BridgeDAO<HIS_RECEIVING_DETAIL> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
