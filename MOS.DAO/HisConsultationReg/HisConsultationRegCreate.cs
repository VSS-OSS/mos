using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisConsultationReg
{
    partial class HisConsultationRegCreate : EntityBase
    {
        public HisConsultationRegCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_CONSULTATION_REG>();
        }

        private BridgeDAO<HIS_CONSULTATION_REG> bridgeDAO;

        public bool Create(HIS_CONSULTATION_REG data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_CONSULTATION_REG> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
