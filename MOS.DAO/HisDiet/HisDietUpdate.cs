using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisDiet
{
    partial class HisDietUpdate : EntityBase
    {
        public HisDietUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DIET>();
        }

        private BridgeDAO<HIS_DIET> bridgeDAO;

        public bool Update(HIS_DIET data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_DIET> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
