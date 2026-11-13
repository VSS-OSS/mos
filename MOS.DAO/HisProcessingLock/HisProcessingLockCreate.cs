using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisProcessingLock
{
    partial class HisProcessingLockCreate : EntityBase
    {
        public HisProcessingLockCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PROCESSING_LOCK>();
        }

        private BridgeDAO<HIS_PROCESSING_LOCK> bridgeDAO;

        public bool Create(HIS_PROCESSING_LOCK data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_PROCESSING_LOCK> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
