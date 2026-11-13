using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisRegimenTemp
{
    partial class HisRegimenTempCheck : EntityBase
    {
        public HisRegimenTempCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_REGIMEN_TEMP>();
        }

        private BridgeDAO<HIS_REGIMEN_TEMP> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
