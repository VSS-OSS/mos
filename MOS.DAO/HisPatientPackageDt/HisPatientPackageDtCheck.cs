using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisPatientPackageDt
{
    partial class HisPatientPackageDtCheck : EntityBase
    {
        public HisPatientPackageDtCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_PATIENT_PACKAGE_DT>();
        }

        private BridgeDAO<HIS_PATIENT_PACKAGE_DT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
