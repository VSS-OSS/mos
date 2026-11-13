using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisHemodialysisSchedule
{
    partial class HisHemodialysisScheduleUpdate : EntityBase
    {
        public HisHemodialysisScheduleUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_HEMODIALYSIS_SCHEDULE>();
        }

        private BridgeDAO<HIS_HEMODIALYSIS_SCHEDULE> bridgeDAO;

        public bool Update(HIS_HEMODIALYSIS_SCHEDULE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_HEMODIALYSIS_SCHEDULE> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
