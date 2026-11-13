using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisAtcGroup
{
    partial class HisAtcGroupUpdate : EntityBase
    {
        public HisAtcGroupUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ATC_GROUP>();
        }

        private BridgeDAO<HIS_ATC_GROUP> bridgeDAO;

        public bool Update(HIS_ATC_GROUP data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_ATC_GROUP> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
