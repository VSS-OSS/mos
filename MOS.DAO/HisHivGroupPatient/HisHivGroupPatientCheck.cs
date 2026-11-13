using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisHivGroupPatient
{
    partial class HisHivGroupPatientCheck : EntityBase
    {
        public HisHivGroupPatientCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_HIV_GROUP_PATIENT>();
        }

        private BridgeDAO<HIS_HIV_GROUP_PATIENT> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
