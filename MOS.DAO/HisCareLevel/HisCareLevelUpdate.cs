using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisCareLevel
{
    partial class HisCareLevelUpdate : EntityBase
    {
        public HisCareLevelUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CARE_LEVEL>();
        }

        private BridgeDAO<HIS_CARE_LEVEL> bridgeDAO;

        public bool Update(HIS_CARE_LEVEL data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_CARE_LEVEL> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
