using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisExpMedimateUsed
{
    partial class HisExpMedimateUsedCheck : EntityBase
    {
        public HisExpMedimateUsedCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_EXP_MEDIMATE_USED>();
        }

        private BridgeDAO<HIS_EXP_MEDIMATE_USED> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
