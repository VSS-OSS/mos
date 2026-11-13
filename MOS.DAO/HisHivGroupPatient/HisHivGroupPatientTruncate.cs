using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisHivGroupPatient
{
    partial class HisHivGroupPatientTruncate : EntityBase
    {
        public HisHivGroupPatientTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_HIV_GROUP_PATIENT>();
        }

        private BridgeDAO<HIS_HIV_GROUP_PATIENT> bridgeDAO;

        public bool Truncate(HIS_HIV_GROUP_PATIENT data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_HIV_GROUP_PATIENT> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
