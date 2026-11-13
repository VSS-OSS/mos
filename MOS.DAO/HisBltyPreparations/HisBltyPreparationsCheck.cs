using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisBltyPreparations
{
    partial class HisBltyPreparationsCheck : EntityBase
    {
        public HisBltyPreparationsCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_BLTY_PREPARATIONS>();
        }

        private BridgeDAO<HIS_BLTY_PREPARATIONS> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
