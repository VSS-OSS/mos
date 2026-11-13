using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisProcessingLock
{
    partial class HisProcessingLockCheck : EntityBase
    {
        public HisProcessingLockCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PROCESSING_LOCK>();
        }

        private BridgeDAO<HIS_PROCESSING_LOCK> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
