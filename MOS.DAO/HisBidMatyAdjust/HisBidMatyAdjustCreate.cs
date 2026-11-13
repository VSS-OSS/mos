using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisBidMatyAdjust
{
    partial class HisBidMatyAdjustCreate : EntityBase
    {
        public HisBidMatyAdjustCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BID_MATY_ADJUST>();
        }

        private BridgeDAO<HIS_BID_MATY_ADJUST> bridgeDAO;

        public bool Create(HIS_BID_MATY_ADJUST data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_BID_MATY_ADJUST> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
