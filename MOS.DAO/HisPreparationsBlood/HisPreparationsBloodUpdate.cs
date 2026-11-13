using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisPreparationsBlood
{
    partial class HisPreparationsBloodUpdate : EntityBase
    {
        public HisPreparationsBloodUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PREPARATIONS_BLOOD>();
        }

        private BridgeDAO<HIS_PREPARATIONS_BLOOD> bridgeDAO;

        public bool Update(HIS_PREPARATIONS_BLOOD data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_PREPARATIONS_BLOOD> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
