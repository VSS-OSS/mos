using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisSpecialistExam
{
    partial class HisSpecialistExamCheck : EntityBase
    {
        public HisSpecialistExamCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SPECIALIST_EXAM>();
        }

        private BridgeDAO<HIS_SPECIALIST_EXAM> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
