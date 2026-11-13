using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisAtcGroup
{
    partial class HisAtcGroupCheck : EntityBase
    {
        public HisAtcGroupCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_ATC_GROUP>();
        }

        private BridgeDAO<HIS_ATC_GROUP> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
