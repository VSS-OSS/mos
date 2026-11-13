using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisConsultationReg
{
    partial class HisConsultationRegCheck : EntityBase
    {
        public HisConsultationRegCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CONSULTATION_REG>();
        }

        private BridgeDAO<HIS_CONSULTATION_REG> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
