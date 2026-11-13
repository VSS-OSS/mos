using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisMimsInteractionLog
{
    partial class HisMimsInteractionLogUpdate : EntityBase
    {
        public HisMimsInteractionLogUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MIMS_INTERACTION_LOG>();
        }

        private BridgeDAO<HIS_MIMS_INTERACTION_LOG> bridgeDAO;

        public bool Update(HIS_MIMS_INTERACTION_LOG data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_MIMS_INTERACTION_LOG> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
