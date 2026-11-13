using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisHemodialysisSchedule
{
    partial class HisHemodialysisScheduleTruncate : EntityBase
    {
        public HisHemodialysisScheduleTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_HEMODIALYSIS_SCHEDULE>();
        }

        private BridgeDAO<HIS_HEMODIALYSIS_SCHEDULE> bridgeDAO;

        public bool Truncate(HIS_HEMODIALYSIS_SCHEDULE data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_HEMODIALYSIS_SCHEDULE> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
