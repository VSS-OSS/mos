using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisReceivingDetail
{
    partial class HisReceivingDetailCreate : EntityBase
    {
        public HisReceivingDetailCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_RECEIVING_DETAIL>();
        }

        private BridgeDAO<HIS_RECEIVING_DETAIL> bridgeDAO;

        public bool Create(HIS_RECEIVING_DETAIL data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_RECEIVING_DETAIL> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
