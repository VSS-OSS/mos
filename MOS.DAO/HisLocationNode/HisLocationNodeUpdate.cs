using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisLocationNode
{
    partial class HisLocationNodeUpdate : EntityBase
    {
        public HisLocationNodeUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_LOCATION_NODE>();
        }

        private BridgeDAO<HIS_LOCATION_NODE> bridgeDAO;

        public bool Update(HIS_LOCATION_NODE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_LOCATION_NODE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
