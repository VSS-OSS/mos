using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisCareLevel
{
    partial class HisCareLevelCheck : EntityBase
    {
        public HisCareLevelCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CARE_LEVEL>();
        }

        private BridgeDAO<HIS_CARE_LEVEL> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
