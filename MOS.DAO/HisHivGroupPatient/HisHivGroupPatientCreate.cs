using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Core;
using System.Collections.Generic;

namespace MOS.DAO.HisHivGroupPatient
{
    partial class HisHivGroupPatientCreate : EntityBase
    {
        public HisHivGroupPatientCreate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_HIV_GROUP_PATIENT>();
        }

        private BridgeDAO<HIS_HIV_GROUP_PATIENT> bridgeDAO;

        public bool Create(HIS_HIV_GROUP_PATIENT data)
        {
            return IsNotNull(data) && bridgeDAO.Create(data);
        }

        public bool CreateList(List<HIS_HIV_GROUP_PATIENT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.CreateList(listData);
        }
    }
}
