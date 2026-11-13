using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisDiet
{
    partial class HisDietCheck : EntityBase
    {
        public HisDietCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DIET>();
        }

        private BridgeDAO<HIS_DIET> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
