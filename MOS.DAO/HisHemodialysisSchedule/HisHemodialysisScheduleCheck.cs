using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System;
using System.Linq;

namespace MOS.DAO.HisHemodialysisSchedule
{
    partial class HisHemodialysisScheduleCheck : EntityBase
    {
        public HisHemodialysisScheduleCheck()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_HEMODIALYSIS_SCHEDULE>();
        }

        private BridgeDAO<HIS_HEMODIALYSIS_SCHEDULE> bridgeDAO;

        public bool IsUnLock(long id)
        {
            return bridgeDAO.IsUnLock(id);
        }
    }
}
