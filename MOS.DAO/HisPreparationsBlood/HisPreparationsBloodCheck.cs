using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisPreparationsBlood
{
    partial class HisPreparationsBloodCheck : EntityBase
    {
        public HisPreparationsBloodCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PREPARATIONS_BLOOD>();
        }

        private BridgeDAO<HIS_PREPARATIONS_BLOOD> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
