using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisServiceTesa
{
    partial class HisServiceTesaUpdate : EntityBase
    {
        public HisServiceTesaUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_TESA>();
        }

        private BridgeDAO<HIS_SERVICE_TESA> bridgeDAO;

        public bool Update(HIS_SERVICE_TESA data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_SERVICE_TESA> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
