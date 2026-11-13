using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisSpecialistExam
{
    partial class HisSpecialistExamCreate : EntityBase
    {
        public HisSpecialistExamCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SPECIALIST_EXAM>();
        }

        private BridgeDAO<HIS_SPECIALIST_EXAM> bridgeDAO;

        public bool Create(HIS_SPECIALIST_EXAM data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_SPECIALIST_EXAM> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
