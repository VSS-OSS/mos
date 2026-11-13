using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisKskMental
{
    partial class HisKskMentalCheck : EntityBase
    {
        public HisKskMentalCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_KSK_MENTAL>();
        }

        private BridgeDAO<HIS_KSK_MENTAL> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
