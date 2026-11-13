using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisMimsPatientProfile
{
    partial class HisMimsPatientProfileCheck : EntityBase
    {
        public HisMimsPatientProfileCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_MIMS_PATIENT_PROFILE>();
        }

        private BridgeDAO<HIS_MIMS_PATIENT_PROFILE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
