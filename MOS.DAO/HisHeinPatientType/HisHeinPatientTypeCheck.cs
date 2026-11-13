using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisHeinPatientType
{
    partial class HisHeinPatientTypeCheck : EntityBase
    {
        public HisHeinPatientTypeCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_HEIN_PATIENT_TYPE>();
        }

        private BridgeDAO<HIS_HEIN_PATIENT_TYPE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
