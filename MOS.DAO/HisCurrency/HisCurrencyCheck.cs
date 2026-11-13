using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisCurrency
{
    partial class HisCurrencyCheck : EntityBase
    {
        public HisCurrencyCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CURRENCY>();
        }

        private BridgeDAO<HIS_CURRENCY> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
