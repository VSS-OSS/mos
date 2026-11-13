using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisProcessingLock
{
    partial class HisProcessingLockUpdate : EntityBase
    {
        public HisProcessingLockUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PROCESSING_LOCK>();
        }

        private BridgeDAO<HIS_PROCESSING_LOCK> bridgeDAO;

        public bool Update(HIS_PROCESSING_LOCK data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_PROCESSING_LOCK> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
