using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisServiceSpeciality
{
    partial class HisServiceSpecialityCheck : EntityBase
    {
        public HisServiceSpecialityCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_SPECIALITY>();
        }

        private BridgeDAO<HIS_SERVICE_SPECIALITY> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
