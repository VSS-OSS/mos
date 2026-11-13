using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisDepaPatientType
{
    partial class HisDepaPatientTypeCheck : EntityBase
    {
        public HisDepaPatientTypeCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_DEPA_PATIENT_TYPE>();
        }

        private BridgeDAO<HIS_DEPA_PATIENT_TYPE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
