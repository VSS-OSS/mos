using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisSpecialistExam
{
    partial class HisSpecialistExamUpdate : EntityBase
    {
        public HisSpecialistExamUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SPECIALIST_EXAM>();
        }

        private BridgeDAO<HIS_SPECIALIST_EXAM> bridgeDAO;

        public bool Update(HIS_SPECIALIST_EXAM data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_SPECIALIST_EXAM> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
