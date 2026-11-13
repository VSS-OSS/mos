using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisServiceExclusive
{
    partial class HisServiceExclusiveUpdate : EntityBase
    {
        public HisServiceExclusiveUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_EXCLUSIVE>();
        }

        private BridgeDAO<HIS_SERVICE_EXCLUSIVE> bridgeDAO;

        public bool Update(HIS_SERVICE_EXCLUSIVE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_SERVICE_EXCLUSIVE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
