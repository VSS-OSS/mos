using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisExpMedimateUsed
{
    partial class HisExpMedimateUsedUpdate : EntityBase
    {
        public HisExpMedimateUsedUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_EXP_MEDIMATE_USED>();
        }

        private BridgeDAO<HIS_EXP_MEDIMATE_USED> bridgeDAO;

        public bool Update(HIS_EXP_MEDIMATE_USED data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_EXP_MEDIMATE_USED> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
