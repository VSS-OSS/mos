using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisHivGroupPatient
{
    partial class HisHivGroupPatientUpdate : EntityBase
    {
        public HisHivGroupPatientUpdate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_HIV_GROUP_PATIENT>();
        }

        private BridgeDAO<HIS_HIV_GROUP_PATIENT> bridgeDAO;

        public bool Update(HIS_HIV_GROUP_PATIENT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Update(data);
        }

        public bool UpdateList(List<HIS_HIV_GROUP_PATIENT> listData)
        {
            return IsNotNull(listData) && bridgeDAO.UpdateList(listData);
        }
    }
}
