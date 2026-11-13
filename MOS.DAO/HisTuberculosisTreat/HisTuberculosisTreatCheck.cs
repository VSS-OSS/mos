using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisTuberculosisTreat
{
    partial class HisTuberculosisTreatCheck : EntityBase
    {
        public HisTuberculosisTreatCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_TUBERCULOSIS_TREAT>();
        }

        private BridgeDAO<HIS_TUBERCULOSIS_TREAT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
