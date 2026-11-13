using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisRegimenTuberculosis
{
    partial class HisRegimenTuberculosisCheck : EntityBase
    {
        public HisRegimenTuberculosisCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_REGIMEN_TUBERCULOSIS>();
        }

        private BridgeDAO<HIS_REGIMEN_TUBERCULOSIS> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
