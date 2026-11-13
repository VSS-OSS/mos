using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisInteractionReason
{
    partial class HisInteractionReasonCreate : EntityBase
    {
        public HisInteractionReasonCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_INTERACTION_REASON>();
        }

        private BridgeDAO<HIS_INTERACTION_REASON> bridgeDAO;

        public bool Create(HIS_INTERACTION_REASON data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_INTERACTION_REASON> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
