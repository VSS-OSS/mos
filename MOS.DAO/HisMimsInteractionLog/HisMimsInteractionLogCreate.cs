using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisMimsInteractionLog
{
    partial class HisMimsInteractionLogCreate : EntityBase
    {
        public HisMimsInteractionLogCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MIMS_INTERACTION_LOG>();
        }

        private BridgeDAO<HIS_MIMS_INTERACTION_LOG> bridgeDAO;

        public bool Create(HIS_MIMS_INTERACTION_LOG data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_MIMS_INTERACTION_LOG> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
