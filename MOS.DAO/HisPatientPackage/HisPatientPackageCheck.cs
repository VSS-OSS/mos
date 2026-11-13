using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisPatientPackage
{
    partial class HisPatientPackageCheck : EntityBase
    {
        public HisPatientPackageCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PATIENT_PACKAGE>();
        }

        private BridgeDAO<HIS_PATIENT_PACKAGE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
