using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisConsultationReg
{
    partial class HisConsultationRegUpdate : EntityBase
    {
        public HisConsultationRegUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CONSULTATION_REG>();
        }

        private BridgeDAO<HIS_CONSULTATION_REG> bridgeDAO;

        public bool Update(HIS_CONSULTATION_REG data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_CONSULTATION_REG> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
