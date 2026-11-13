using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSpecialistExam
{
    partial class HisSpecialistExamTruncate : EntityBase
    {
        public HisSpecialistExamTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SPECIALIST_EXAM>();
        }

        private BridgeDAO<HIS_SPECIALIST_EXAM> bridgeDAO;

        public bool Truncate(HIS_SPECIALIST_EXAM data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_SPECIALIST_EXAM> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
