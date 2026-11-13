using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisServiceSpeciality
{
    partial class HisServiceSpecialityTruncate : EntityBase
    {
        public HisServiceSpecialityTruncate()
            : base()
        {
            bridgeDAO = new BridgeDAO<HIS_SERVICE_SPECIALITY>();
        }

        private BridgeDAO<HIS_SERVICE_SPECIALITY> bridgeDAO;

        public bool Truncate(HIS_SERVICE_SPECIALITY data)
        {
            return IsNotNull(data) && IsGreaterThanZero(data.ID) && bridgeDAO.Truncate(data.ID);
        }

        public bool TruncateList(List<HIS_SERVICE_SPECIALITY> listData)
        {
            return IsNotNullOrEmpty(listData) && bridgeDAO.TruncateListRaw(listData);
        }
    }
}
